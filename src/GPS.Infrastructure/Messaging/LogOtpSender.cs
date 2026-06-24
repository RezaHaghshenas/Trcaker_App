using GPS.Application.Abstractions.Messaging;
using Microsoft.Extensions.Logging;

namespace GPS.Infrastructure.Messaging;

public sealed class LogOtpSender(ILogger<LogOtpSender> logger) : IOtpSender
{
    public Task SendAsync(string mobileNumber, string code, CancellationToken cancellationToken)
    {
        logger.LogInformation("OTP code for {MobileNumber}: {Code}", mobileNumber, code);
        return Task.CompletedTask;
    }
}
