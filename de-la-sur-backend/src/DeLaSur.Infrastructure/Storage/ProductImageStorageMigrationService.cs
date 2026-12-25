using DeLaSur.Application.Abstractions.Storage;
using DeLaSur.Domain.Products;
using DeLaSur.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DeLaSur.Infrastructure.Storage;

internal sealed class ProductImageStorageMigrationService(
    IServiceScopeFactory scopeFactory,
    ILogger<ProductImageStorageMigrationService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
            ApplicationDbContext context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            IFileStorage storage = scope.ServiceProvider.GetRequiredService<IFileStorage>();

            List<ProductImage> legacyImages = await context.ProductImages
                .Where(image => image.StorageKey == null && image.Data != null)
                .ToListAsync(stoppingToken);

            foreach (ProductImage image in legacyImages)
            {
                string extension = Path.GetExtension(image.FileName);
                string key = $"products/{image.ProductId}/{Guid.NewGuid():N}{extension}";
                await storage.UploadAsync(key, image.Data!, image.ContentType, stoppingToken);
                image.MoveToStorage(key);
                await context.SaveChangesAsync(stoppingToken);
            }

            if (legacyImages.Count > 0 && logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("Migrated {ImageCount} product images from SQL Server to object storage.",
                    legacyImages.Count);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Normal application shutdown.
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Could not migrate legacy product images to object storage.");
        }
    }
}
