namespace GPS.Application.Authentication;

public sealed record AuthResponse(
    string SessionToken,
    DateTimeOffset ExpiresAt,
    Guid UserAccountId,
    string FullName,
    string MobileNumber,
    Guid DeviceId,
    string DeviceIdentifier);
