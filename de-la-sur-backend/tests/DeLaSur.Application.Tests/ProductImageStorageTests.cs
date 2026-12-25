using System.Diagnostics.CodeAnalysis;
using DeLaSur.Application.Abstractions.Storage;
using DeLaSur.Application.Products;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Products;
using DeLaSur.Infrastructure.Database;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Microsoft.Extensions.Logging.Abstractions;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable",
    Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class ProductImageStorageTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();

    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task First_uploaded_image_becomes_primary_automatically()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Product product = await CreateProduct(context);
        var storage = new RecordingFileStorage();

        Result<int> result = await new AddProductImageCommandHandler(context, Scope(context, storage))
            .Handle(new AddProductImageCommand(product.Id, "ring.jpg", "image/jpeg", [1, 2, 3], false), default);

        ProductImage image = await context.ProductImages.SingleAsync();
        Assert.True(result.IsSuccess);
        Assert.True(image.IsPrimary);
        Assert.Equal("ring.jpg", image.FileName);
        Assert.StartsWith($"products/{product.Id}/", image.StorageKey);
        Assert.Equal([1, 2, 3], storage.Files[image.StorageKey!]);
    }

    [Fact]
    public async Task New_primary_image_demotes_previous_primary()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Product product = await CreateProduct(context);
        var storage = new RecordingFileStorage();
        var handler = new AddProductImageCommandHandler(context, Scope(context, storage));
        Result<int> first = await handler.Handle(
            new AddProductImageCommand(product.Id, "first.jpg", "image/jpeg", [1], false), default);

        Result<int> second = await handler.Handle(
            new AddProductImageCommand(product.Id, "second.png", "image/png", [2], true), default);

        context.ChangeTracker.Clear();
        ProductImage[] images = await context.ProductImages.OrderBy(x => x.SortOrder).ToArrayAsync();
        Assert.True(first.IsSuccess);
        Assert.True(second.IsSuccess);
        Assert.False(images[0].IsPrimary);
        Assert.True(images[1].IsPrimary);
    }

    [Fact]
    public async Task Deleting_primary_image_removes_storage_object_and_promotes_replacement()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Product product = await CreateProduct(context);
        var storage = new RecordingFileStorage();
        var addHandler = new AddProductImageCommandHandler(context, Scope(context, storage));
        Result<int> primary = await addHandler.Handle(
            new AddProductImageCommand(product.Id, "primary.jpg", "image/jpeg", [1], false), default);
        Result<int> replacement = await addHandler.Handle(
            new AddProductImageCommand(product.Id, "replacement.jpg", "image/jpeg", [2], false), default);
        string deletedKey = (await context.ProductImages.SingleAsync(x => x.Id == primary.Value)).StorageKey!;

        Result result = await new DeleteProductImageCommandHandler(context, Scope(context, storage))
            .Handle(new DeleteProductImageCommand(product.Id, primary.Value), default);

        context.ChangeTracker.Clear();
        ProductImage remaining = await context.ProductImages.SingleAsync();
        Assert.True(result.IsSuccess);
        Assert.Equal(replacement.Value, remaining.Id);
        Assert.True(remaining.IsPrimary);
        Assert.Contains(deletedKey, storage.DeletedKeys);
        Assert.DoesNotContain(deletedKey, storage.Files.Keys);
    }

    [Fact]
    public async Task Upload_failure_does_not_create_database_record()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Product product = await CreateProduct(context);
        var storage = new RecordingFileStorage { FailUploads = true };

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new AddProductImageCommandHandler(context, Scope(context, storage)).Handle(
                new AddProductImageCommand(product.Id, "failed.jpg", "image/jpeg", [1], false), default));

        Assert.Empty(await context.ProductImages.ToListAsync());
    }

    [Fact]
    public async Task Delete_failure_does_not_restore_a_committed_database_record()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Product product = await CreateProduct(context);
        var storage = new RecordingFileStorage();
        Result<int> uploaded = await new AddProductImageCommandHandler(context, Scope(context, storage)).Handle(
            new AddProductImageCommand(product.Id, "image.jpg", "image/jpeg", [1], false), default);
        storage.FailDeletes = true;

        Result result = await new DeleteProductImageCommandHandler(context, Scope(context, storage))
            .Handle(new DeleteProductImageCommand(product.Id, uploaded.Value), default);

        context.ChangeTracker.Clear();
        Assert.True(result.IsSuccess);
        Assert.Null(await context.ProductImages.SingleOrDefaultAsync(x => x.Id == uploaded.Value));
        Assert.Single(storage.Files);

    }

    [Fact]
    public async Task Download_returns_bytes_from_storage()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Product product = await CreateProduct(context);
        var storage = new RecordingFileStorage();
        Result<int> uploaded = await new AddProductImageCommandHandler(context, Scope(context, storage)).Handle(
            new AddProductImageCommand(product.Id, "image.webp", "image/webp", [4, 5, 6], false), default);

        Result<ProductImageFileResponse> result = await new GetProductImageFileQueryHandler(context, storage)
            .Handle(new GetProductImageFileQuery(uploaded.Value), default);

        Assert.True(result.IsSuccess);
        Assert.Equal([4, 5, 6], result.Value.Data);
        Assert.Equal("image/webp", result.Value.ContentType);
        Assert.Equal("image.webp", result.Value.FileName);
    }

    [Fact]
    public async Task Missing_image_returns_not_found_without_calling_storage()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var storage = new RecordingFileStorage();

        Result<ProductImageFileResponse> result = await new GetProductImageFileQueryHandler(context, storage)
            .Handle(new GetProductImageFileQuery(999), default);

        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.ImageNotFound(999), result.Error);
        Assert.Equal(0, storage.DownloadCount);
    }

    [Fact]
    public async Task Image_limit_rejects_seventh_upload_without_calling_storage()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Product product = await CreateProduct(context);
        var storage = new RecordingFileStorage();
        var handler = new AddProductImageCommandHandler(context, Scope(context, storage));
        for (int index = 1; index <= 6; index++)
        {
            Result<int> result = await handler.Handle(
                new AddProductImageCommand(product.Id, $"image-{index}.jpg", "image/jpeg", [(byte)index], false),
                default);
            Assert.True(result.IsSuccess);
        }
        int uploadsBeforeRejectedCall = storage.UploadCount;

        Result<int> rejected = await handler.Handle(
            new AddProductImageCommand(product.Id, "image-7.jpg", "image/jpeg", [7], false), default);

        Assert.True(rejected.IsFailure);
        Assert.Equal(ProductErrors.ImageLimit, rejected.Error);
        Assert.Equal(uploadsBeforeRejectedCall, storage.UploadCount);
    }

    private static ProductImageMutationScope Scope(ApplicationDbContext context, IFileStorage storage) =>
        new(context, storage, NullLogger<ProductImageMutationScope>.Instance);

    [Fact]
    public async Task Later_failure_rolls_back_rows_preserves_old_files_and_removes_new_uploads()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Product product = await CreateProduct(context);
        var storage = new RecordingFileStorage();
        ProductImageMutationScope scope = Scope(context, storage);
        var add = new AddProductImageCommandHandler(context, scope);
        Result<int> existing = await add.Handle(new(product.Id, "existing.jpg", "image/jpeg", [1], false), default);
        string existingKey = Assert.Single(storage.Files).Key;
        var delete = new DeleteProductImageCommandHandler(context, scope);

        Result result = await scope.ExecuteAsync(async () =>
        {
            Assert.True((await delete.Handle(new(product.Id, existing.Value), default)).IsSuccess);
            Assert.True((await add.Handle(new(product.Id, "new.jpg", "image/jpeg", [2], false), default)).IsSuccess);
            Assert.Contains(existingKey, storage.Files.Keys);
            return Result.Failure(ProductErrors.ImageLimit);
        }, default);

        context.ChangeTracker.Clear();
        Assert.True(result.IsFailure);
        Assert.Equal(existing.Value, (await context.ProductImages.SingleAsync()).Id);
        Assert.Equal(existingKey, Assert.Single(storage.Files).Key);
    }

    [Fact]
    public async Task Exception_after_upload_compensates_storage_and_rolls_back_database()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Product product = await CreateProduct(context);
        var storage = new RecordingFileStorage();
        ProductImageMutationScope scope = Scope(context, storage);
        var add = new AddProductImageCommandHandler(context, scope);

        await Assert.ThrowsAsync<InvalidOperationException>(() => scope.ExecuteAsync<Result>(async () =>
        {
            await add.Handle(new(product.Id, "new.jpg", "image/jpeg", [2], false), default);
            throw new InvalidOperationException("A later operation failed");
        }, default));

        context.ChangeTracker.Clear();
        Assert.Empty(await context.ProductImages.ToListAsync());
        Assert.Empty(storage.Files);
    }

    private static async Task<Product> CreateProduct(ApplicationDbContext context)
    {
        string suffix = Guid.NewGuid().ToString("N")[..8];
        var item = new Item($"Anillo {suffix}", null);
        var productType = new ProductType($"RING-{suffix}", $"Anillo {suffix}");
        context.AddRange(item, productType);
        await context.SaveChangesAsync();
        var product = new Product(item.Id, productType.Id, $"SKU-{suffix}", null, null, "None");
        context.Products.Add(product);
        await context.SaveChangesAsync();
        return product;
    }

    private sealed class RecordingFileStorage : IFileStorage
    {
        public Dictionary<string, byte[]> Files { get; } = [];
        public List<string> DeletedKeys { get; } = [];
        public bool FailUploads { get; set; }
        public bool FailDeletes { get; set; }
        public int UploadCount { get; private set; }
        public int DownloadCount { get; private set; }

        public Task UploadAsync(
            string key, byte[] data, string contentType, CancellationToken cancellationToken = default)
        {
            UploadCount++;
            if (FailUploads)
            {
                throw new InvalidOperationException("S3 upload failed");
            }
            Files[key] = data;
            return Task.CompletedTask;
        }

        public Task<byte[]> DownloadAsync(string key, CancellationToken cancellationToken = default)
        {
            DownloadCount++;
            return Task.FromResult(Files[key]);
        }

        public Task DeleteAsync(string key, CancellationToken cancellationToken = default)
        {
            if (FailDeletes)
            {
                throw new InvalidOperationException("S3 delete failed");
            }
            DeletedKeys.Add(key);
            Files.Remove(key);
            return Task.CompletedTask;
        }
    }
}
