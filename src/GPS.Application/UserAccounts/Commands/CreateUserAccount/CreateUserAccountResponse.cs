namespace GPS.Application.UserAccounts.Commands.CreateUserAccount;

public sealed record CreateUserAccountResponse(
    Guid Id,
    string FullName,
    string MobileNumber,
    string? Email,
    bool IsActive,
    DateTimeOffset CreatedAt);
