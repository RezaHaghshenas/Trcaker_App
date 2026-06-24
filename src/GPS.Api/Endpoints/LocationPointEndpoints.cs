using FluentValidation;
using GPS.Application.LocationPoints.Commands.RecordLocationPoint;
using MediatR;

namespace GPS.Api.Endpoints;

public static class LocationPointEndpoints
{
    public static IEndpointRouteBuilder MapLocationPointEndpoints(this IEndpointRouteBuilder app)
    {
        var locationPoints = app.MapGroup("/api/location-points")
            .WithTags("Location Points");

        locationPoints.MapPost("/", RecordLocationPointAsync)
            .WithName("RecordLocationPoint")
            .WithOpenApi();

        return app;
    }

    private static async Task<IResult> RecordLocationPointAsync(
        RecordLocationPointCommand command,
        ISender sender,
        Microsoft.Extensions.Configuration.IConfiguration configuration,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var configuredKey = configuration["DeviceRecordingApiKey"];
        if (!string.IsNullOrWhiteSpace(configuredKey))
        {
            var requestKey = httpContext.Request.Headers["X-Device-ApiKey"].ToString();
            if (string.IsNullOrWhiteSpace(requestKey))
            {
                requestKey = httpContext.Request.Query["apiKey"].ToString();
            }

            if (requestKey != configuredKey)
            {
                return Results.Unauthorized();
            }
        }

        try
        {
            var response = await sender.Send(command, cancellationToken);

            return response is null ? Results.NotFound() : Results.Created($"/api/location-points/{response.Id}", response);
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
