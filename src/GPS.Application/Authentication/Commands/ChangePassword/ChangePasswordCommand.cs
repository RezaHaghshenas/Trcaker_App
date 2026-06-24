using MediatR;

namespace GPS.Application.Authentication.Commands.ChangePassword;

public sealed record ChangePasswordCommand(
    string SessionToken,
    string CurrentPassword,
    string NewPassword) : IRequest;
