using GPS.Application.Abstractions.Security;
using GPS.Application.Abstractions.Messaging;
using GPS.Infrastructure.Messaging;
using GPS.Infrastructure.Security;
using Microsoft.Extensions.DependencyInjection;

namespace GPS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddHttpClient();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<ITokenGenerator, TokenGenerator>();
        services.AddScoped<IOtpSender, ParsGreenOtpSender>();

        return services;
    }
}
