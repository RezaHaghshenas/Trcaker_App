using FluentValidation;
using GPS.Application.UserAccounts.Commands.CreateUserAccount;
using GPS.Application.UserAccounts.Commands.DeactivateUserAccount;
using GPS.Application.UserAccounts.Commands.UpdateUserAccount;
using GPS.Application.UserAccounts.Queries.GetUserAccountById;
using GPS.Application.UserAccounts.Queries.GetUserAccounts;
using MediatR;

namespace GPS.Api.Endpoints;

public static class UserAccountEndpoints
{
    public static IEndpointRouteBuilder MapUserAccountEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/user-accounts")
            .WithTags("User Accounts");

        group.MapPost("/", CreateUserAccountAsync)
            .WithName("CreateUserAccount")
            .WithOpenApi();

        var secured = group.MapGroup("/")
            .AddEndpointFilter<GPS.Api.Filters.AuthenticationFilter>();

        secured.MapGet("/", GetUserAccountsAsync)
            .WithName("GetUserAccounts")
            .WithOpenApi();

        secured.MapGet("/{id:guid}", GetUserAccountByIdAsync)
            .WithName("GetUserAccountById")
            .WithOpenApi();

        secured.MapPut("/{id:guid}", UpdateUserAccountAsync)
            .WithName("UpdateUserAccount")
            .WithOpenApi();

        secured.MapPost("/{id:guid}/deactivate", DeactivateUserAccountAsync)
            .WithName("DeactivateUserAccount")
            .WithOpenApi();

        return app;
    }

    private static async Task<IResult> CreateUserAccountAsync(
        CreateUserAccountCommand command,
        ISender sender,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await sender.Send(command, cancellationToken);
            return Results.Created($"/api/user-accounts/{response.Id}", response);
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

    private static async Task<IResult> GetUserAccountsAsync(
        ISender sender,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await sender.Send(
                new GetUserAccountsQuery(pageNumber, pageSize),
                cancellationToken);

            return Results.Ok(response);
        }
        catch (ValidationException exception)
        {
            return Results.ValidationProblem(ToValidationErrors(exception));
        }
    }

    private static async Task<IResult> GetUserAccountByIdAsync(
        Guid id,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var response = await sender.Send(new GetUserAccountByIdQuery(id), cancellationToken);

        return response is null ? Results.NotFound() : Results.Ok(response);
    }

    private static async Task<IResult> UpdateUserAccountAsync(
        Guid id,
        UpdateUserAccountRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        try
        {
            var command = new UpdateUserAccountCommand(id, request.FullName, request.Email);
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

    private static async Task<IResult> DeactivateUserAccountAsync(
        Guid id,
        ISender sender,
        CancellationToken cancellationToken)
    {
        try
        {
            var deactivated = await sender.Send(new DeactivateUserAccountCommand(id), cancellationToken);

            return deactivated ? Results.NoContent() : Results.NotFound();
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
