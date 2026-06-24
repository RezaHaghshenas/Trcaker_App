using GPS.Api.Endpoints;
using GPS.Api.Hubs;
using GPS.Api.Notifications;
using GPS.Application;
using GPS.Application.Abstractions.Notifications;
using GPS.Infrastructure;
using GPS.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR();
builder.Services.AddScoped<ISignalRNotificationService, SignalRNotificationService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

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
