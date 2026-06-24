using GPS.Application.Abstractions.Persistence;
using GPS.Application.Abstractions.Security;
using GPS.Domain.Entities;
using MediatR;

namespace GPS.Application.Authentication.Commands.LoginWithPassword;

public sealed class LoginWithPasswordCommandHandler(
    IDeviceRepository deviceRepository,
    IUserSessionRepository userSessionRepository,
    IPasswordHasher passwordHasher,
    ITokenGenerator tokenGenerator) : IRequestHandler<LoginWithPasswordCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(LoginWithPasswordCommand request, CancellationToken cancellationToken)
    {
        var device = await deviceRepository.GetByIdentifierWithUserAccountAsync(
            request.DeviceIdentifier,
            cancellationToken);

        if (device?.UserAccount is null
            || !device.UserAccount.IsActive
            || !passwordHasher.Verify(request.Password, device.UserAccount.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid login credentials.");
        }

        var token = tokenGenerator.CreateToken();
        var expiresAt = DateTimeOffset.UtcNow.AddHours(24);
        var session = new UserSession
        {
            UserAccountId = device.UserAccountId,
            TokenHash = tokenGenerator.Hash(token),
            ExpiresAt = expiresAt
        };

        await userSessionRepository.AddAsync(session, cancellationToken);

        return new AuthResponse(
            token,
            expiresAt,
            device.UserAccount.Id,
            device.UserAccount.FullName,
            device.UserAccount.MobileNumber,
            device.Id,
            device.DeviceIdentifier);
    }
}
