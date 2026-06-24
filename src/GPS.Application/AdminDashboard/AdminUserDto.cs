using GPS.Domain.Entities;

namespace GPS.Application.AdminDashboard;

public sealed record AdminUserDto(
    Guid Id,
    string FullName,
    string MobileNumber,
    string? Email,
    bool IsActive,
    DateTimeOffset CreatedAt)
{
    public static AdminUserDto FromEntity(UserAccount userAccount)
    {
        return new AdminUserDto(
            userAccount.Id,
            userAccount.FullName,
            userAccount.MobileNumber,
            userAccount.Email,
            userAccount.IsActive,
            userAccount.CreatedAt);
    }
}
