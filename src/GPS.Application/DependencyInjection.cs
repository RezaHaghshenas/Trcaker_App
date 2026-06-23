using FluentValidation;
using GPS.Application.Common.Behaviors;
using GPS.Application.Devices.Commands.ChangeDeviceStatus;
using GPS.Application.Devices.Commands.CreateDevice;
using GPS.Application.Devices.Commands.UpdateDevice;
using GPS.Application.Devices.Queries.GetDevices;
using GPS.Application.Devices.Queries.GetDevicesByUserAccount;
using GPS.Application.UserAccounts.Commands.CreateUserAccount;
using GPS.Application.UserAccounts.Commands.DeactivateUserAccount;
using GPS.Application.UserAccounts.Commands.UpdateUserAccount;
using GPS.Application.UserAccounts.Queries.GetUserAccounts;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace GPS.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(configuration =>
            configuration.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddScoped<IValidator<CreateDeviceCommand>, CreateDeviceCommandValidator>();
        services.AddScoped<IValidator<GetDevicesQuery>, GetDevicesQueryValidator>();
        services.AddScoped<IValidator<GetDevicesByUserAccountQuery>, GetDevicesByUserAccountQueryValidator>();
        services.AddScoped<IValidator<UpdateDeviceCommand>, UpdateDeviceCommandValidator>();
        services.AddScoped<IValidator<ChangeDeviceStatusCommand>, ChangeDeviceStatusCommandValidator>();
        services.AddScoped<IValidator<CreateUserAccountCommand>, CreateUserAccountCommandValidator>();
        services.AddScoped<IValidator<GetUserAccountsQuery>, GetUserAccountsQueryValidator>();
        services.AddScoped<IValidator<UpdateUserAccountCommand>, UpdateUserAccountCommandValidator>();
        services.AddScoped<IValidator<DeactivateUserAccountCommand>, DeactivateUserAccountCommandValidator>();

        return services;
    }
}
