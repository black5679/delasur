using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Users;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Users.GetCurrent;

public sealed record CurrentUserResponse(
    int Id, string Email, string FirstName, string LastName, IReadOnlyList<string> Roles);
