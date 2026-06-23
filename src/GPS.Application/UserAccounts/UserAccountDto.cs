using GPS.Domain.Entities;

namespace GPS.Application.UserAccounts;

public sealed record UserAccountDto(
    Guid Id,
    string FullName,
    string MobileNumber,
    string? Email,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt)
{
    public static UserAccountDto FromEntity(UserAccount userAccount)
    {
        return new UserAccountDto(
            userAccount.Id,
            userAccount.FullName,
            userAccount.MobileNumber,
            userAccount.Email,
            userAccount.IsActive,
            userAccount.CreatedAt,
            userAccount.UpdatedAt);
    }
}
