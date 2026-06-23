using MediatR;

namespace GPS.Application.Devices.Queries.GetDevicesByUserAccount;

public sealed record GetDevicesByUserAccountQuery(Guid UserAccountId) : IRequest<IReadOnlyList<DeviceDto>>;
