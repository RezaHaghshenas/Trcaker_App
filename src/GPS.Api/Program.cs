using GPS.Api.Endpoints;
using GPS.Api.Hubs;
using GPS.Api.Notifications;
using GPS.Application;
using GPS.Application.Abstractions.Notifications;
using GPS.Infrastructure;
using GPS.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR();
builder.Services.AddScoped<ISignalRNotificationService, SignalRNotificationService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.SetIsOriginAllowed(origin => true)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var app = builder.Build();

// Run EF Core database migrations on startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<GpsDbContext>();
    dbContext.Database.Migrate();

    var passwordHasher = scope.ServiceProvider.GetRequiredService<GPS.Application.Abstractions.Security.IPasswordHasher>();
    new DbSeeder(dbContext, passwordHasher).Seed();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseHttpsRedirection();
app.MapHub<TrackingHub>("/hubs/tracking");

app.MapAdminDashboardEndpoints();
app.MapAppEndpoints();
app.MapAuthEndpoints();
app.MapUserAccountEndpoints();
app.MapDeviceEndpoints();
app.MapLocationPointEndpoints();
app.MapTrackingEndpoints();
app.MapDevicePresenceEndpoints();

app.Run();
