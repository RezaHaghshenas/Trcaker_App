using FluentValidation;
using GPS.Application.AdminDashboard.Queries.GetAdminDevices;
using GPS.Application.AdminDashboard.Queries.GetAdminOverview;
using GPS.Application.AdminDashboard.Queries.GetAdminUsers;
using MediatR;

namespace GPS.Api.Endpoints;

public static class AdminDashboardEndpoints
{
    public static IEndpointRouteBuilder MapAdminDashboardEndpoints(this IEndpointRouteBuilder app)
    {
        var admin = app.MapGroup("/api/admin")
            .WithTags("Admin Dashboard")
            .AddEndpointFilter<GPS.Api.Filters.AuthenticationFilter>();

        admin.MapGet("/overview", GetOverviewAsync)
            .WithName("GetAdminOverview")
            .WithOpenApi();

        admin.MapGet("/users", GetUsersAsync)
            .WithName("GetAdminUsers")
            .WithOpenApi();

        admin.MapGet("/devices", GetDevicesAsync)
            .WithName("GetAdminDevices")
            .WithOpenApi();

        return app;
    }

    private static async Task<IResult> GetOverviewAsync(
        ISender sender,
        CancellationToken cancellationToken)
    {
        var response = await sender.Send(new GetAdminOverviewQuery(), cancellationToken);

        return Results.Ok(response);
    }

    private static async Task<IResult> GetUsersAsync(
        ISender sender,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await sender.Send(
                new GetAdminUsersQuery(pageNumber, pageSize),
                cancellationToken);

            return Results.Ok(response);
        }
        catch (ValidationException exception)
        {
            return Results.ValidationProblem(ToValidationErrors(exception));
        }
    }

    private static async Task<IResult> GetDevicesAsync(
        ISender sender,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await sender.Send(
                new GetAdminDevicesQuery(pageNumber, pageSize),
                cancellationToken);

            return Results.Ok(response);
        }
        catch (ValidationException exception)
        {
            return Results.ValidationProblem(ToValidationErrors(exception));
        }
    }

    private static Dictionary<string, string[]> ToValidationErrors(ValidationException exception)
    {
        return exception.Errors
            .GroupBy(error => error.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.ErrorMessage).ToArray());
    }
}
