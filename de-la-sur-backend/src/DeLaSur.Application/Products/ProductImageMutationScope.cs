using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Storage;
using DeLaSur.SharedKernel;
using Microsoft.Extensions.Logging;

namespace DeLaSur.Application.Products;

// Scoped per request and shared by the composite command and its image handlers.
internal sealed class ProductImageMutationScope(
    IApplicationDbContext context, IFileStorage storage, ILogger<ProductImageMutationScope> logger)
{
    private readonly List<string> uploads = [];
    private readonly List<string> deletions = [];
    private bool active;

    private static readonly Action<ILogger, string, Exception?> CleanupFailed = LoggerMessage.Define<string>(
        LogLevel.Error, new EventId(3100, "ProductImageCleanupFailed"),
        "Product image storage cleanup failed for {StorageKey}; retry deletion after checking database references");

    public async Task<T> ExecuteAsync<T>(Func<Task<T>> operation, CancellationToken cancellationToken) where T : Result
    {
        if (active)
        {
            return await operation();
        }

        await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction = await context.BeginTransactionAsync(cancellationToken);
        active = true;
        bool commitAttempted = false;
        try
        {
            T result = await operation();
            if (result.IsFailure)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                await CleanupAsync(uploads);
                return result;
            }

            commitAttempted = true;
            await transaction.CommitAsync(cancellationToken);
            // A storage outage must not turn a committed database mutation into a failed request.
            await CleanupAsync(deletions);
            return result;
        }
        catch
        {
            if (!commitAttempted)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                await CleanupAsync(uploads);
            }
            // If commit acknowledgement is lost, retain uploads: the DB may have committed.
            throw;
        }
        finally
        {
            active = false;
            uploads.Clear();
            deletions.Clear();
        }
    }

    public async Task UploadAsync(string key, byte[] data, string contentType, CancellationToken cancellationToken)
    {
        uploads.Add(key);
        await storage.UploadAsync(key, data, contentType, cancellationToken);
    }

    public void DeleteAfterCommit(string key) => deletions.Add(key);

    private async Task CleanupAsync(List<string> keys)
    {
        foreach (string key in keys)
        {
            try
            {
                await storage.DeleteAsync(key, CancellationToken.None);
            }
            catch (Exception exception)
            {
                CleanupFailed(logger, key, exception);
            }
        }
    }
}
