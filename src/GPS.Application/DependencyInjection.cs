using FluentValidation;
using GPS.Application.Common.Behaviors;
using GPS.Application.UserAccounts.Commands.CreateUserAccount;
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
        services.AddScoped<IValidator<CreateUserAccountCommand>, CreateUserAccountCommandValidator>();

        return services;
    }
}
