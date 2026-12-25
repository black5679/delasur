using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Authorization;
using DeLaSur.Application.Products;
using DeLaSur.SharedKernel;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace DeLaSur.Api.Endpoints.Products;

internal sealed class ProductEndpoints : IEndpoint
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.Products).WithTags(Tags.Products).RequireAuthorization(PermissionCodes.ProductsManage);
        group.MapGet("", async (IQueryHandler<GetProductsQuery, IReadOnlyList<ProductResponse>> h, CancellationToken ct) => (await h.Handle(new(), ct)).Match(Results.Ok, CustomResults.Problem));
        group.MapGet("materials", async (IQueryHandler<GetRecipeMaterialsQuery, IReadOnlyList<RecipeMaterialResponse>> h, CancellationToken ct) => (await h.Handle(new(), ct)).Match(Results.Ok, CustomResults.Problem));
        group.MapGet("{id:int}", async (int id, IQueryHandler<GetProductByIdQuery, ProductResponse> h, CancellationToken ct) => (await h.Handle(new(id), ct)).Match(Results.Ok, CustomResults.Problem));
        group.MapPost("", CreateWithImages).DisableAntiforgery();
        group.MapPut("{id:int}", UpdateWithImages).DisableAntiforgery();
        group.MapDelete("{id:int}", async (int id, ICommandHandler<DeactivateProductCommand> h, CancellationToken ct) => (await h.Handle(new(id), ct)).Match(Results.NoContent, CustomResults.Problem));
        group.MapPost("{id:int}/images", UploadImage).DisableAntiforgery();
        group.MapDelete("{productId:int}/images/{imageId:int}", async (int productId, int imageId,
            ICommandHandler<DeleteProductImageCommand> h, CancellationToken ct) =>
            (await h.Handle(new(productId, imageId), ct)).Match(Results.NoContent, CustomResults.Problem));
    }

    private static async Task<IResult> UpdateWithImages(
        int id, [FromForm] string product, [FromForm] string deletedImageIds, [FromForm] List<IFormFile>? images,
        ICommandHandler<UpdateProductWithImagesCommand> handler, CancellationToken cancellationToken)
    {
        UpdateProductCommand? command;
        int[] removedIds;
        try
        {
            command = JsonSerializer.Deserialize<UpdateProductCommand>(product, SerializerOptions);
            removedIds = JsonSerializer.Deserialize<int[]>(deletedImageIds, SerializerOptions) ?? [];
        }
        catch (JsonException)
        {
            return Results.BadRequest(new { detail = "Los datos del producto no son válidos." });
        }
        images ??= [];
        if (command is null || command.Id != id || images.Count > 6)
        {
            return Results.BadRequest(new { detail = "La solicitud de actualización no es válida." });
        }
        List<ProductImageUpload> files = [];
        foreach (IFormFile image in images)
        {
            Result<byte[]> content = await ReadImage(image, cancellationToken);
            if (content.IsFailure)
            {
                return Results.BadRequest(new { detail = content.Error.Description });
            }
            files.Add(new(Path.GetFileName(image.FileName), image.ContentType, content.Value));
        }
        Result result = await handler.Handle(new(command, removedIds, files), cancellationToken);
        return result.Match(Results.NoContent, CustomResults.Problem);
    }

    private static async Task<IResult> CreateWithImages(
        [FromForm] string product, [FromForm] List<IFormFile>? images,
        ICommandHandler<CreateProductWithImagesCommand, int> handler, CancellationToken cancellationToken)
    {
        CreateProductCommand? command;
        try
        {
            command = JsonSerializer.Deserialize<CreateProductCommand>(product, SerializerOptions);
        }
        catch (JsonException)
        {
            return Results.BadRequest(new { detail = "Los datos del producto no son válidos." });
        }
        images ??= [];
        if (command is null || images.Count > 6)
        {
            return Results.BadRequest(new { detail = "El producto admite hasta 6 imágenes." });
        }
        List<ProductImageUpload> files = [];
        foreach (IFormFile image in images)
        {
            Result<byte[]> content = await ReadImage(image, cancellationToken);
            if (content.IsFailure)
            {
                return Results.BadRequest(new { detail = content.Error.Description });
            }
            files.Add(new(Path.GetFileName(image.FileName), image.ContentType, content.Value));
        }
        Result<int> result = await handler.Handle(new(command, files), cancellationToken);
        return result.Match(id => Results.Created($"/api/Products/{id}", new { id }), CustomResults.Problem);
    }

    private static async Task<IResult> UploadImage(
        int id, IFormFile file, [FromForm] bool isPrimary,
        ICommandHandler<AddProductImageCommand, int> handler, CancellationToken cancellationToken)
    {
        Result<byte[]> content = await ReadImage(file, cancellationToken);
        if (content.IsFailure)
        {
            return Results.BadRequest(new { detail = content.Error.Description });
        }
        Result<int> result = await handler.Handle(new AddProductImageCommand(
            id, Path.GetFileName(file.FileName), file.ContentType, content.Value, isPrimary), cancellationToken);
        return result.Match(imageId => Results.Created($"/api/ProductImages/{imageId}", new { id = imageId }),
            CustomResults.Problem);
    }

    private static async Task<Result<byte[]>> ReadImage(IFormFile file, CancellationToken cancellationToken)
    {
        string[] allowedTypes = ["image/jpeg", "image/png", "image/webp"];
        if (file.Length is <= 0 or > 5 * 1024 * 1024 || !allowedTypes.Contains(file.ContentType))
        {
            return Result.Failure<byte[]>(Error.Problem("ProductImages.InvalidFile",
                "Usa imágenes JPG, PNG o WebP de hasta 5 MB."));
        }
        await using Stream stream = file.OpenReadStream();
        using var memory = new MemoryStream();
        await stream.CopyToAsync(memory, cancellationToken);
        return memory.ToArray();
    }
}
