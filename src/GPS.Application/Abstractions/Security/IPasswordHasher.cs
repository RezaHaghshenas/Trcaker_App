namespace GPS.Application.Abstractions.Security;

public interface IPasswordHasher
{
    string Hash(string password);
}
