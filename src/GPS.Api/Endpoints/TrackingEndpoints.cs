using FluentValidation;
using GPS.Application.Tracking.Queries.GetDeviceTrackingStatus;
using GPS.Application.Tracking.Queries.GetLastLocation;
using GPS.Application.Tracking.Queries.GetLocationHistory;
using GPS.Application.Tracking.Queries.GetMyTrackedDevices;
using GPS.Application.Authentication;
using MediatR;


namespace GPS.Api.Endpoints;

public static class TrackingEndpoints
{
    public static IEndpointRouteBuilder MapTrackingEndpoints(this IEndpointRouteBuilder app)
    {
        var tracking = app.MapGroup("/api/tracking")
            .WithTags("Tracking");

        tracking.MapGet("/devices/{deviceIdentifier}/last-location", GetLastLocationAsync)
            .WithName("GetLastLocation")
            .WithOpenApi();

        tracking.MapGet("/devices/{deviceIdentifier}/locations", GetLocationHistoryAsync)
            .WithName("GetLocationHistory")
            .WithOpenApi();

        tracking.MapGet("/devices/{deviceIdentifier}/status", GetDeviceStatusAsync)
            .WithName("GetDeviceTrackingStatus")
            .WithOpenApi();

        tracking.MapGet("/my-devices", GetMyTrackedDevicesAsync)
            .WithName("GetMyTrackedDevices")
            .WithOpenApi();

        return app;
    }

    private static async Task<IResult> GetLastLocationAsync(
        string deviceIdentifier,
        string sessionToken,
        SessionResolver sessionResolver,
        ISender sender,
        CancellationToken cancellationToken)
    {
        try
        {
            await sessionResolver.ResolveAsync(sessionToken, cancellationToken);
            var response = await sender.Send(new GetLastLocationQuery(deviceIdentifier), cancellationToken);

            return response is null ? Results.NotFound() : Results.Ok(response);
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

    private static async Task<IResult> GetLocationHistoryAsync(
        string deviceIdentifier,
        DateTimeOffset from,
        DateTimeOffset to,
        string sessionToken,
        SessionResolver sessionResolver,
        ISender sender,
        CancellationToken cancellationToken)
    {
        try
        {
            await sessionResolver.ResolveAsync(sessionToken, cancellationToken);
            var response = await sender.Send(
                new GetLocationHistoryQuery(deviceIdentifier, from, to),
                cancellationToken);

            return response is null ? Results.NotFound() : Results.Ok(response);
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

    private static async Task<IResult> GetDeviceStatusAsync(
        string deviceIdentifier,
        string sessionToken,
        SessionResolver sessionResolver,
        ISender sender,
        CancellationToken cancellationToken)
    {
        try
        {
            await sessionResolver.ResolveAsync(sessionToken, cancellationToken);
            var response = await sender.Send(
                new GetDeviceTrackingStatusQuery(deviceIdentifier),
                cancellationToken);

            return response is null ? Results.NotFound() : Results.Ok(response);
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

    private static async Task<IResult> GetMyTrackedDevicesAsync(
        string sessionToken,
        ISender sender,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(new GetMyTrackedDevicesQuery(sessionToken), cancellationToken);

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
