using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Users.GetById;

public sealed record GetUserByIdQuery(int UserId) : IQuery<UserResponse>;
