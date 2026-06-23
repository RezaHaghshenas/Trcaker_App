using MediatR;

namespace GPS.Application.UserAccounts.Commands.UpdateUserAccount;

public sealed record UpdateUserAccountCommand(
    Guid Id,
    string FullName,
    string? Email) : IRequest<UserAccountDto?>;
