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

public sealed record GetComplaintsQuery(int Page = 1, int PageSize = 10, string? Search = null, string? Type = null, string? Status = null) : IQuery<PagedResponse<ComplaintResponse>>;
