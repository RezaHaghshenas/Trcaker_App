using GPS.Application.Abstractions.Persistence;
using GPS.Application.Abstractions.Security;
using GPS.Application.UserAccounts.Events;
using GPS.Domain.Entities;
using MediatR;

namespace GPS.Application.UserAccounts.Commands.CreateUserAccount;

public sealed class CreateUserAccountCommandHandler(
    IUserAccountRepository userAccountRepository,
    IPasswordHasher passwordHasher,
    IPublisher publisher) : IRequestHandler<CreateUserAccountCommand, CreateUserAccountResponse>
{
    public async Task<CreateUserAccountResponse> Handle(
        CreateUserAccountCommand request,
        CancellationToken cancellationToken)
    {
        if (await userAccountRepository.ExistsByMobileNumberAsync(request.MobileNumber, cancellationToken))
        {
            throw new InvalidOperationException("A user account with this mobile number already exists.");
        }

        if (!string.IsNullOrWhiteSpace(request.Email)
            && await userAccountRepository.ExistsByEmailAsync(request.Email, cancellationToken))
        {
            throw new InvalidOperationException("A user account with this email already exists.");
        }

        var userAccount = new UserAccount
        {
            FullName = request.FullName.Trim(),
            MobileNumber = request.MobileNumber.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            PasswordHash = passwordHasher.Hash(request.Password),
            IsActive = true
        };

        await userAccountRepository.AddAsync(userAccount, cancellationToken);
        await publisher.Publish(new UserAccountCreatedEvent(userAccount.Id), cancellationToken);

        return new CreateUserAccountResponse(
            userAccount.Id,
            userAccount.FullName,
            userAccount.MobileNumber,
            userAccount.Email,
            userAccount.IsActive,
            userAccount.CreatedAt);
    }
}
