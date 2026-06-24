using GPS.Api.Endpoints;
using GPS.Application;
using GPS.Infrastructure;
using GPS.Persistence;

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
app.MapAdminDashboardEndpoints();
app.MapAppEndpoints();
app.MapAuthEndpoints();
app.MapUserAccountEndpoints();
app.MapDeviceEndpoints();
app.MapLocationPointEndpoints();
app.MapTrackingEndpoints();
app.MapDevicePresenceEndpoints();

app.Run();
