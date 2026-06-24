using System.Security.Cryptography;
using System.Text;
using GPS.Application.Abstractions.Security;

namespace GPS.Infrastructure.Security;

public sealed class TokenGenerator : ITokenGenerator
{
    public string CreateToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
    }

    public string Hash(string value)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(bytes);
    }
}
