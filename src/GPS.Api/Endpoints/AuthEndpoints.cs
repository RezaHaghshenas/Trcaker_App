using FluentValidation;
using GPS.Application.Authentication.Commands.ChangeMobileNumber;
using GPS.Application.Authentication.Commands.ChangePassword;
using GPS.Application.Authentication.Commands.LoginWithPassword;
using GPS.Application.Authentication.Commands.RequestLoginOtp;
using GPS.Application.Authentication.Commands.RequestMobileNumberChangeOtp;
using GPS.Application.Authentication.Commands.RequestPasswordResetOtp;
using GPS.Application.Authentication.Commands.ResetPassword;
using GPS.Application.Authentication.Commands.VerifyLoginOtp;
using GPS.Application.Authentication;
using MediatR;


namespace GPS.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var auth = app.MapGroup("/api/auth")
            .WithTags("Authentication");

        auth.MapPost("/login/password", LoginWithPasswordAsync)
            .WithName("LoginWithPassword")
            .WithOpenApi();

        auth.MapPost("/login/otp/request", RequestLoginOtpAsync)
            .WithName("RequestLoginOtp")
            .WithOpenApi();

        auth.MapPost("/login/otp/verify", VerifyLoginOtpAsync)
            .WithName("VerifyLoginOtp")
            .WithOpenApi();

        auth.MapPost("/password/change", ChangePasswordAsync)
            .WithName("ChangePassword")
            .WithOpenApi();

        auth.MapPost("/password/reset/request", RequestPasswordResetOtpAsync)
            .WithName("RequestPasswordResetOtp")
            .WithOpenApi();

        auth.MapPost("/password/reset", ResetPasswordAsync)
            .WithName("ResetPassword")
            .WithOpenApi();

        auth.MapPost("/mobile-number/change/request", RequestMobileNumberChangeOtpAsync)
            .WithName("RequestMobileNumberChangeOtp")
            .WithOpenApi();

        auth.MapPost("/mobile-number/change", ChangeMobileNumberAsync)
            .WithName("ChangeMobileNumber")
            .WithOpenApi();

        return app;
    }

    private static async Task<IResult> LoginWithPasswordAsync(
        LoginWithPasswordCommand command,
        ISender sender,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(command, cancellationToken);
            return Results.Ok(response);
        }
        catch (ValidationException exception)
        {
            return Results.ValidationProblem(ToValidationErrors(exception));
        }
        catch (UnauthorizedAccessException)
        {
            return Results.Unauthorized();
        }
    }

    private static async Task<IResult> RequestLoginOtpAsync(
        RequestLoginOtpCommand command,
        ISender sender,
        CancellationToken cancellationToken)
    {
        return await SendNoContentAsync(command, sender, cancellationToken);
    }

    private static async Task<IResult> VerifyLoginOtpAsync(
        VerifyLoginOtpCommand command,
        ISender sender,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(command, cancellationToken);
            return Results.Ok(response);
        }
        catch (ValidationException exception)
        {
            return Results.ValidationProblem(ToValidationErrors(exception));
        }
        catch (UnauthorizedAccessException)
        {
            return Results.Unauthorized();
        }
    }

    private static async Task<IResult> ChangePasswordAsync(
        ChangePasswordCommand command,
        ISender sender,
        CancellationToken cancellationToken)
    {
        return await SendNoContentAsync(command, sender, cancellationToken);
    }

    private static async Task<IResult> RequestPasswordResetOtpAsync(
        RequestPasswordResetOtpCommand command,
        ISender sender,
        CancellationToken cancellationToken)
    {
        return await SendNoContentAsync(command, sender, cancellationToken);
    }

    private static async Task<IResult> ResetPasswordAsync(
        ResetPasswordCommand command,
        ISender sender,
        CancellationToken cancellationToken)
    {
        return await SendNoContentAsync(command, sender, cancellationToken);
    }

    private static async Task<IResult> RequestMobileNumberChangeOtpAsync(
        RequestMobileNumberChangeOtpCommand command,
        ISender sender,
        CancellationToken cancellationToken)
    {
        return await SendNoContentAsync(command, sender, cancellationToken);
    }

    private static async Task<IResult> ChangeMobileNumberAsync(
        ChangeMobileNumberCommand command,
        ISender sender,
        CancellationToken cancellationToken)
    {
        return await SendNoContentAsync(command, sender, cancellationToken);
    }

    private static async Task<IResult> SendNoContentAsync<TCommand>(
        TCommand command,
        ISender sender,
        CancellationToken cancellationToken)
        where TCommand : IRequest
    {
        try
        {
            await sender.Send(command, cancellationToken);
            return Results.NoContent();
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
        catch (InvalidOperationException exception)
        {
            return Results.Conflict(new { exception.Message });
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
