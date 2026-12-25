using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Abstractions.Storage;
using DeLaSur.Domain.Products;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Products;

public sealed record AddProductImageCommand(
    int ProductId, string FileName, string ContentType, byte[] Data, bool IsPrimary) : ICommand<int>;
