using MediatR;

namespace GPS.Application.Authentication.Commands.LoginWithPassword;

public sealed record LoginWithPasswordCommand(
    string DeviceIdentifier,
    string Password) : IRequest<AuthResponse>;
