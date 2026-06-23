using FluentValidation;
using GPS.Application.Common.Behaviors;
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
        services.AddScoped<IValidator<CreateUserAccountCommand>, CreateUserAccountCommandValidator>();
        services.AddScoped<IValidator<GetUserAccountsQuery>, GetUserAccountsQueryValidator>();
        services.AddScoped<IValidator<UpdateUserAccountCommand>, UpdateUserAccountCommandValidator>();
        services.AddScoped<IValidator<DeactivateUserAccountCommand>, DeactivateUserAccountCommandValidator>();

        return services;
    }
}
