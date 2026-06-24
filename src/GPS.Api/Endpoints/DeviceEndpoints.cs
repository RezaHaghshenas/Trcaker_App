using FluentValidation;
using GPS.Application.Devices.Commands.ChangeDeviceStatus;
using GPS.Application.Devices.Commands.CreateDevice;
using GPS.Application.Devices.Commands.UpdateDevice;
using GPS.Application.Devices.Queries.GetDeviceById;
using GPS.Application.Devices.Queries.GetDevices;
using GPS.Application.Devices.Queries.GetDevicesByUserAccount;
using MediatR;

namespace GPS.Api.Endpoints;

public static class DeviceEndpoints
{
    public static IEndpointRouteBuilder MapDeviceEndpoints(this IEndpointRouteBuilder app)
    {
        var devices = app.MapGroup("/api/devices")
            .WithTags("Devices")
            .AddEndpointFilter<GPS.Api.Filters.AuthenticationFilter>();

        devices.MapPost("/", CreateDeviceAsync)
            .WithName("CreateDevice")
            .WithOpenApi();

        devices.MapGet("/", GetDevicesAsync)
            .WithName("GetDevices")
            .WithOpenApi();

        devices.MapGet("/{id:guid}", GetDeviceByIdAsync)
            .WithName("GetDeviceById")
            .WithOpenApi();

        devices.MapGet("/by-user/{userAccountId:guid}", GetDevicesByUserAccountAsync)
            .WithName("GetDevicesByUserAccount")
            .WithOpenApi();

        devices.MapPut("/{id:guid}", UpdateDeviceAsync)
            .WithName("UpdateDevice")
            .WithOpenApi();

        devices.MapPost("/{id:guid}/status", ChangeDeviceStatusAsync)
            .WithName("ChangeDeviceStatus")
            .WithOpenApi();

        return app;
    }

    private static async Task<IResult> CreateDeviceAsync(
        CreateDeviceCommand command,
        ISender sender,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(command, cancellationToken);
            return Results.Created($"/api/devices/{response.Id}", response);
        }
        catch (ValidationException exception)
        {
            return Results.ValidationProblem(ToValidationErrors(exception));
        }
        catch (InvalidOperationException exception)
        {
            return Results.Conflict(new { exception.Message });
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
            var response = await sender.Send(new GetDevicesQuery(pageNumber, pageSize), cancellationToken);

            return Results.Ok(response);
        }
        catch (ValidationException exception)
        {
            return Results.ValidationProblem(ToValidationErrors(exception));
        }
    }

    private static async Task<IResult> GetDeviceByIdAsync(
        Guid id,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var response = await sender.Send(new GetDeviceByIdQuery(id), cancellationToken);

        return response is null ? Results.NotFound() : Results.Ok(response);
    }

    private static async Task<IResult> GetDevicesByUserAccountAsync(
        Guid userAccountId,
        ISender sender,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(
                new GetDevicesByUserAccountQuery(userAccountId),
                cancellationToken);

            return Results.Ok(response);
        }
        catch (ValidationException exception)
        {
            return Results.ValidationProblem(ToValidationErrors(exception));
        }
    }

    private static async Task<IResult> UpdateDeviceAsync(
        Guid id,
        UpdateDeviceRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        try
        {
            var command = new UpdateDeviceCommand(
                id,
                request.SimCardMobileNumber,
                request.Imei,
                request.FirmwareVersion);

            var response = await sender.Send(command, cancellationToken);

            return response is null ? Results.NotFound() : Results.Ok(response);
        }
        catch (ValidationException exception)
        {
            return Results.ValidationProblem(ToValidationErrors(exception));
        }
        catch (InvalidOperationException exception)
        {
            return Results.Conflict(new { exception.Message });
        }
    }

    private static async Task<IResult> ChangeDeviceStatusAsync(
        Guid id,
        ChangeDeviceStatusRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(
                new ChangeDeviceStatusCommand(id, request.Status),
                cancellationToken);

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
