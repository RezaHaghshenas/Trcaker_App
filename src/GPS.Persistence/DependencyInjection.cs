using GPS.Application.Abstractions.Persistence;
using GPS.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GPS.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' was not found.");

        services.AddDbContext<GpsDbContext>(options =>
            options.UseNpgsql(connectionString, npgsqlOptions =>
                npgsqlOptions.MigrationsAssembly(typeof(GpsDbContext).Assembly.FullName)));

        services.AddScoped<IDeviceRepository, DeviceRepository>();
        services.AddScoped<ILocationPointRepository, LocationPointRepository>();
        services.AddScoped<IUserAccountRepository, UserAccountRepository>();
        services.AddScoped<IUserSessionRepository, UserSessionRepository>();
        services.AddScoped<IOtpCodeRepository, OtpCodeRepository>();

        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = configuration.GetConnectionString("Redis")
                ?? throw new InvalidOperationException("Connection string 'Redis' was not found.");
        });

        services.AddSingleton<GPS.Application.Abstractions.Caching.ICacheService, GPS.Persistence.Caching.RedisCacheService>();

        return services;
    }
}
