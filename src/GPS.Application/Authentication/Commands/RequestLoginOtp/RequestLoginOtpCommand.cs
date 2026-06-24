using MediatR;

namespace GPS.Application.Authentication.Commands.RequestLoginOtp;

public sealed record RequestLoginOtpCommand(
    string DeviceIdentifier,
    string MobileNumber) : IRequest;
