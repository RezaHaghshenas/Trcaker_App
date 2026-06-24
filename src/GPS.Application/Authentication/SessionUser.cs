namespace GPS.Application.Authentication;

public sealed record SessionUser(
    Guid UserAccountId,
    string FullName,
    string MobileNumber);
