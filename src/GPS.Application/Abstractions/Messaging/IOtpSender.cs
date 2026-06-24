namespace GPS.Application.Abstractions.Messaging;

public interface IOtpSender
{
    Task SendAsync(string mobileNumber, string code, CancellationToken cancellationToken);
}
