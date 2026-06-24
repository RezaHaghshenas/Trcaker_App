namespace GPS.Application.AppBackend;

public sealed record AppHomeDto(
    AppProfileDto Profile,
    IReadOnlyList<AppDeviceDto> Devices);
