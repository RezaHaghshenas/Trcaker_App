namespace GPS.Application.AppBackend;

public sealed record AppProfileDto(
    Guid UserAccountId,
    string FullName,
    string MobileNumber,
    string? Email,
    bool IsActive);
