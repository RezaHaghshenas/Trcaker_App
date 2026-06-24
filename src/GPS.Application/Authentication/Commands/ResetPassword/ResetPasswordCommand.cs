using MediatR;

namespace GPS.Application.Authentication.Commands.ResetPassword;

public sealed record ResetPasswordCommand(
    string DeviceIdentifier,
    string MobileNumber,
    string Code,
    string NewPassword) : IRequest;
