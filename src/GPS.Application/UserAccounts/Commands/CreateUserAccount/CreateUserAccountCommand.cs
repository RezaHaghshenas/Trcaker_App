using MediatR;

namespace GPS.Application.UserAccounts.Commands.CreateUserAccount;

public sealed record CreateUserAccountCommand(
    string FullName,
    string MobileNumber,
    string? Email,
    string Password) : IRequest<CreateUserAccountResponse>;
