using System.Net;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Email;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Complaints;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DeLaSur.Application.Complaints;

public sealed record ComplaintResponse(int Id, string Code, DateTime CreatedAt, string ConsumerName,
    string DocumentType, string DocumentNumber, string Address, string Phone, string Email, bool IsMinor,
    string? RepresentativeName, string? RepresentativeAddress, string? RepresentativePhone,
    string? RepresentativeEmail, string GoodType, string GoodDescription, decimal? ClaimedAmount,
    string Type, string Detail, string Request, string Status, string? ProviderResponse, DateTime? RespondedAt);
