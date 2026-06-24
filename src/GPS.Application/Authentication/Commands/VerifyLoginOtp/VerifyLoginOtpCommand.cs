using MediatR;

namespace GPS.Application.Authentication.Commands.VerifyLoginOtp;

public sealed record VerifyLoginOtpCommand(
    string DeviceIdentifier,
    string MobileNumber,
    string Code) : IRequest<AuthResponse>;
