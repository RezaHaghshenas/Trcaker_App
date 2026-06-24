using MediatR;

namespace GPS.Application.Authentication.Commands.RequestPasswordResetOtp;

public sealed record RequestPasswordResetOtpCommand(
    string DeviceIdentifier,
    string MobileNumber) : IRequest;
