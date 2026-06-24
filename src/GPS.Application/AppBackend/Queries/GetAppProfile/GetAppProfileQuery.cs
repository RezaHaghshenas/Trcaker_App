using MediatR;

namespace GPS.Application.AppBackend.Queries.GetAppProfile;

public sealed record GetAppProfileQuery(string SessionToken) : IRequest<AppProfileDto>;
