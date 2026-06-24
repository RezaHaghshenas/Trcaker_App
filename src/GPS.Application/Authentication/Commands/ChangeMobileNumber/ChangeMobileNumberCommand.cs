using MediatR;

namespace GPS.Application.Authentication.Commands.ChangeMobileNumber;

public sealed record ChangeMobileNumberCommand(
    string SessionToken,
    string NewMobileNumber,
    string Code) : IRequest;
