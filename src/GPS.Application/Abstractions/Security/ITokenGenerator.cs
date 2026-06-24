namespace GPS.Application.Abstractions.Security;

public interface ITokenGenerator
{
    string CreateToken();
    string Hash(string value);
}
