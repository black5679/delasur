using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Users.Get;

public sealed record GetUsersQuery : IQuery<IEnumerable<GetUsersResponse>>;
