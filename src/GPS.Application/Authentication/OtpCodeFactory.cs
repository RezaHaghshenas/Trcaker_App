using System.Security.Cryptography;

namespace GPS.Application.Authentication;

internal static class OtpCodeFactory
{
    public static string Create()
    {
        return RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
    }
}
