using FluentValidation;
using GPS.Application.AppBackend.Queries.GetAppDevices;
using GPS.Application.AppBackend.Queries.GetAppHome;
using GPS.Application.AppBackend.Queries.GetAppProfile;
using GPS.Application.Authentication;
using MediatR;

namespace GPS.Api.Endpoints;

public static class AppEndpoints
{
    public static IEndpointRouteBuilder MapAppEndpoints(this IEndpointRouteBuilder app)
    {
        var appApi = app.MapGroup("/api/app")
            .WithTags("App");

        appApi.MapGet("/home", GetHomeAsync)
            .WithName("GetAppHome")
            .WithOpenApi();

        appApi.MapGet("/profile", GetProfileAsync)
            .WithName("GetAppProfile")
            .WithOpenApi();

        appApi.MapGet("/devices", GetDevicesAsync)
            .WithName("GetAppDevices")
            .WithOpenApi();

        return app;
    }

    private static async Task<IResult> GetHomeAsync(
        string sessionToken,
        ISender sender,
        CancellationToken cancellationToken)
    {
        return await SendAsync(new GetAppHomeQuery(sessionToken), sender, cancellationToken);
    }

    private static async Task<IResult> GetProfileAsync(
        string sessionToken,
        ISender sender,
        CancellationToken cancellationToken)
    {
        return await SendAsync(new GetAppProfileQuery(sessionToken), sender, cancellationToken);
    }

    private static async Task<IResult> GetDevicesAsync(
        string sessionToken,
        ISender sender,
        CancellationToken cancellationToken)
    {
        return await SendAsync(new GetAppDevicesQuery(sessionToken), sender, cancellationToken);
    }

    private static async Task<IResult> SendAsync<TResponse>(
        IRequest<TResponse> query,
        ISender sender,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(query, cancellationToken);
            return Results.Ok(response);
        }
        catch (ValidationException exception)
        {
            return Results.ValidationProblem(ToValidationErrors(exception));
        }
        catch (SubscriptionExpiredException)
        {
            return Results.Json(new { error = "SubscriptionExpired", message = "اشتراک شما به پایان رسیده است." }, statusCode: 403);
        }
        catch (UnauthorizedAccessException)
        {
            return Results.Unauthorized();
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
