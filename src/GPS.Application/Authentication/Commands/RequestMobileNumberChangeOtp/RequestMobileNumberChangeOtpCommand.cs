using MediatR;

namespace GPS.Application.Authentication.Commands.RequestMobileNumberChangeOtp;

public sealed record RequestMobileNumberChangeOtpCommand(
    string SessionToken,
    string NewMobileNumber) : IRequest;
