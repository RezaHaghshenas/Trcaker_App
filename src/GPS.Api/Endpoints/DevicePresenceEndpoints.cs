using FluentValidation;
using GPS.Application.DevicePresence.Queries.GetDevicePresence;
using MediatR;

namespace GPS.Api.Endpoints;

public static class DevicePresenceEndpoints
{
    public static IEndpointRouteBuilder MapDevicePresenceEndpoints(this IEndpointRouteBuilder app)
    {
        var presence = app.MapGroup("/api/device-presence")
            .WithTags("Device Presence");

        presence.MapGet("/{deviceIdentifier}", GetDevicePresenceAsync)
            .WithName("GetDevicePresence")
            .WithOpenApi();

        return app;
    }

    private static async Task<IResult> GetDevicePresenceAsync(
        string deviceIdentifier,
        ISender sender,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(new GetDevicePresenceQuery(deviceIdentifier), cancellationToken);

            return response is null ? Results.NotFound() : Results.Ok(response);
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
