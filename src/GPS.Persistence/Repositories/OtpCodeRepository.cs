using GPS.Application.Abstractions.Persistence;
using GPS.Domain.Entities;
using GPS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace GPS.Persistence.Repositories;

internal sealed class OtpCodeRepository(GpsDbContext dbContext) : IOtpCodeRepository
{
    public Task<OtpCode?> GetLatestActiveAsync(
        Guid userAccountId,
        string mobileNumber,
        OtpPurpose purpose,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        return dbContext.OtpCodes
            .Where(otpCode => otpCode.UserAccountId == userAccountId
                && otpCode.MobileNumber == mobileNumber.Trim()
                && otpCode.Purpose == purpose
                && otpCode.UsedAt == null
                && otpCode.ExpiresAt > now)
            .OrderByDescending(otpCode => otpCode.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<List<OtpCode>> GetRecentOtpsAsync(
        Guid userAccountId,
        OtpPurpose purpose,
        DateTimeOffset since,
        CancellationToken cancellationToken)
    {
        return dbContext.OtpCodes
            .Where(otpCode => otpCode.UserAccountId == userAccountId
                && otpCode.Purpose == purpose
                && otpCode.CreatedAt >= since)
            .OrderByDescending(otpCode => otpCode.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(OtpCode otpCode, CancellationToken cancellationToken)
    {
        await dbContext.OtpCodes.AddAsync(otpCode, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task UpdateAsync(OtpCode otpCode, CancellationToken cancellationToken)
    {
        dbContext.OtpCodes.Update(otpCode);
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
