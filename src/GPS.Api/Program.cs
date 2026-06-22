using FluentValidation;
using GPS.Application;
using GPS.Application.UserAccounts.Commands.CreateUserAccount;
using GPS.Infrastructure;
using GPS.Persistence;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var userAccounts = app.MapGroup("/api/user-accounts")
    .WithTags("User Accounts");

userAccounts.MapPost("/", async (
        CreateUserAccountCommand command,
        ISender sender,
        CancellationToken cancellationToken) =>
    {
        try
        {
            var response = await sender.Send(command, cancellationToken);
            return Results.Created($"/api/user-accounts/{response.Id}", response);
        }
        catch (ValidationException exception)
        {
            var errors = exception.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).ToArray());

            return Results.ValidationProblem(errors);
        }
        catch (InvalidOperationException exception)
        {
            return Results.Conflict(new { exception.Message });
        }
    })
    .WithName("CreateUserAccount")
    .WithOpenApi();

app.Run();
