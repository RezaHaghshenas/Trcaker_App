using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using GPS.Application.Abstractions.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace GPS.Infrastructure.Messaging;

public sealed class ParsGreenOtpSender(
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration,
    ILogger<ParsGreenOtpSender> logger) : IOtpSender
{
    public async Task SendAsync(string mobileNumber, string code, CancellationToken cancellationToken)
    {
        var apiKey = configuration["SmsGateway:ApiKey"];

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            logger.LogWarning("ParsGreen SMS API Key is not configured. Falling back to logging. OTP for {MobileNumber}: {Code}", mobileNumber, code);
            return;
        }

        try
        {
            var httpClient = httpClientFactory.CreateClient();
            var request = new HttpRequestMessage(HttpMethod.Post, "https://sms.parsgreen.ir/Apiv2/Message/SendOtp");
            
            request.Headers.Add("Accept", "application/json");
            request.Headers.Add("Authorization", $"basic apikey:{apiKey}");

            var payload = new
            {
                Mobile = mobileNumber,
                SmsCode = code,
                AddName = true
            };

            var jsonPayload = JsonSerializer.Serialize(payload);
            request.Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            logger.LogInformation("Sending SMS OTP to {MobileNumber} via ParsGreen...", mobileNumber);

            var response = await httpClient.SendAsync(request, cancellationToken);
            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                logger.LogInformation("SMS OTP sent successfully to {MobileNumber} via ParsGreen.", mobileNumber);
            }
            else
            {
                logger.LogError("Failed to send SMS OTP via ParsGreen to {MobileNumber}. Status Code: {StatusCode}. Response: {Response}", 
                    mobileNumber, response.StatusCode, responseContent);
            }
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An error occurred while sending SMS OTP via ParsGreen to {MobileNumber}.", mobileNumber);
        }
    }
}
