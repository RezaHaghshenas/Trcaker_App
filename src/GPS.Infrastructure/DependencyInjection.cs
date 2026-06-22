using GPS.Application.Abstractions.Security;
using GPS.Infrastructure.Security;
using Microsoft.Extensions.DependencyInjection;

namespace GPS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IPasswordHasher, PasswordHasher>();

        return services;
    }
}
