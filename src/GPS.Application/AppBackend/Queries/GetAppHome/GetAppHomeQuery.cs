using MediatR;

namespace GPS.Application.AppBackend.Queries.GetAppHome;

public sealed record GetAppHomeQuery(string SessionToken) : IRequest<AppHomeDto>;
