namespace GPS.Api.Endpoints;

public sealed record UpdateDeviceRequest(
    string SimCardMobileNumber,
    string? Imei,
    string? FirmwareVersion);
