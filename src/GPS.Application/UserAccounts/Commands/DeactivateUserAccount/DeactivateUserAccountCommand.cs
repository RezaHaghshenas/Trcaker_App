using MediatR;

namespace GPS.Application.UserAccounts.Commands.DeactivateUserAccount;

public sealed record DeactivateUserAccountCommand(Guid Id) : IRequest<bool>;
