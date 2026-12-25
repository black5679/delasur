using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Users;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Users.Manage;

public sealed record UpdateUserCommand(int Id, string Email, string FirstName, string LastName, string? Password, List<string> Roles, bool IsActive) : ICommand;
