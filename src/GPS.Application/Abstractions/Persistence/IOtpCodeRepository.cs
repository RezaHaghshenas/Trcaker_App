using GPS.Domain.Entities;
using GPS.Domain.Enums;

namespace GPS.Application.Abstractions.Persistence;

public interface IOtpCodeRepository
{
    Task<OtpCode?> GetLatestActiveAsync(
        Guid userAccountId,
        string mobileNumber,
        OtpPurpose purpose,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    Task<List<OtpCode>> GetRecentOtpsAsync(
        Guid userAccountId,
        OtpPurpose purpose,
        DateTimeOffset since,
        CancellationToken cancellationToken);

    Task AddAsync(OtpCode otpCode, CancellationToken cancellationToken);
    Task UpdateAsync(OtpCode otpCode, CancellationToken cancellationToken);
}
