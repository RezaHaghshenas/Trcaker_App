using System.Net.Http;
using System.Text.Json;
using GPS.Application.Abstractions.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace GPS.Infrastructure.Messaging;

public sealed class KavenegarOtpSender(
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration,
    ILogger<KavenegarOtpSender> logger) : IOtpSender
{
    public async Task SendAsync(string mobileNumber, string code, CancellationToken cancellationToken)
    {
        var apiKey = configuration["SmsGateway:ApiKey"] ?? "YOUR_KAVENEGAR_API_KEY_HERE";
        var template = configuration["SmsGateway:TemplateName"] ?? "otp-verification";

        if (apiKey == "YOUR_KAVENEGAR_API_KEY_HERE" || string.IsNullOrWhiteSpace(apiKey))
        {
            logger.LogWarning("Kavenegar SMS API Key is not configured. Falling back to logging. OTP for {MobileNumber}: {Code}", mobileNumber, code);
            return;
        }

        try
        {
            var httpClient = httpClientFactory.CreateClient();
            var url = $"https://api.kavenegar.com/v1/{apiKey}/verify/lookup.json?receptor={mobileNumber}&token={code}&template={template}";

            logger.LogInformation("Sending SMS OTP to {MobileNumber} via Kavenegar...", mobileNumber);

            var response = await httpClient.GetAsync(url, cancellationToken);
            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                logger.LogInformation("SMS OTP sent successfully to {MobileNumber}.", mobileNumber);
            }
            else
            {
                logger.LogError("Failed to send SMS OTP to {MobileNumber}. Status Code: {StatusCode}. Response: {Response}", 
                    mobileNumber, response.StatusCode, responseContent);
            }
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while sending SMS OTP to {MobileNumber}.", mobileNumber);
        }
    }
}
