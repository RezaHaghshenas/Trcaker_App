using FluentValidation;
using GPS.Application.AdminDashboard.Queries.GetAdminDevices;
using GPS.Application.AdminDashboard.Queries.GetAdminUsers;
using GPS.Application.AppBackend.Queries.GetAppDevices;
using GPS.Application.AppBackend.Queries.GetAppHome;
using GPS.Application.AppBackend.Queries.GetAppProfile;
using GPS.Application.Authentication;
using GPS.Application.Authentication.Commands.ChangeMobileNumber;
using GPS.Application.Authentication.Commands.ChangePassword;
using GPS.Application.Authentication.Commands.LoginWithPassword;
using GPS.Application.Authentication.Commands.RequestLoginOtp;
using GPS.Application.Authentication.Commands.RequestMobileNumberChangeOtp;
using GPS.Application.Authentication.Commands.RequestPasswordResetOtp;
using GPS.Application.Authentication.Commands.ResetPassword;
using GPS.Application.Authentication.Commands.VerifyLoginOtp;
using GPS.Application.Common.Behaviors;
using GPS.Application.DevicePresence.Queries.GetDevicePresence;
using GPS.Application.Devices.Commands.ChangeDeviceStatus;
using GPS.Application.Devices.Commands.CreateDevice;
using GPS.Application.Devices.Commands.UpdateDevice;
using GPS.Application.Devices.Queries.GetDevices;
using GPS.Application.Devices.Queries.GetDevicesByUserAccount;
using GPS.Application.LocationPoints.Commands.RecordLocationPoint;
using GPS.Application.Tracking.Queries.GetDeviceTrackingStatus;
using GPS.Application.Tracking.Queries.GetLastLocation;
using GPS.Application.Tracking.Queries.GetLocationHistory;
using GPS.Application.Tracking.Queries.GetMyTrackedDevices;
using GPS.Application.UserAccounts.Commands.CreateUserAccount;
using GPS.Application.UserAccounts.Commands.DeactivateUserAccount;
using GPS.Application.UserAccounts.Commands.UpdateUserAccount;
using GPS.Application.UserAccounts.Queries.GetUserAccounts;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace GPS.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(configuration =>
            configuration.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        services.AddScoped<SessionResolver>();
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddScoped<IValidator<GetAdminUsersQuery>, GetAdminUsersQueryValidator>();
        services.AddScoped<IValidator<GetAdminDevicesQuery>, GetAdminDevicesQueryValidator>();
        services.AddScoped<IValidator<GetAppHomeQuery>, GetAppHomeQueryValidator>();
        services.AddScoped<IValidator<GetAppProfileQuery>, GetAppProfileQueryValidator>();
        services.AddScoped<IValidator<GetAppDevicesQuery>, GetAppDevicesQueryValidator>();
        services.AddScoped<IValidator<LoginWithPasswordCommand>, LoginWithPasswordCommandValidator>();
        services.AddScoped<IValidator<RequestLoginOtpCommand>, RequestLoginOtpCommandValidator>();
        services.AddScoped<IValidator<VerifyLoginOtpCommand>, VerifyLoginOtpCommandValidator>();
        services.AddScoped<IValidator<ChangePasswordCommand>, ChangePasswordCommandValidator>();
        services.AddScoped<IValidator<RequestPasswordResetOtpCommand>, RequestPasswordResetOtpCommandValidator>();
        services.AddScoped<IValidator<ResetPasswordCommand>, ResetPasswordCommandValidator>();
        services.AddScoped<IValidator<RequestMobileNumberChangeOtpCommand>, RequestMobileNumberChangeOtpCommandValidator>();
        services.AddScoped<IValidator<ChangeMobileNumberCommand>, ChangeMobileNumberCommandValidator>();
        services.AddScoped<IValidator<GetDevicePresenceQuery>, GetDevicePresenceQueryValidator>();
        services.AddScoped<IValidator<CreateDeviceCommand>, CreateDeviceCommandValidator>();
        services.AddScoped<IValidator<GetDevicesQuery>, GetDevicesQueryValidator>();
        services.AddScoped<IValidator<GetDevicesByUserAccountQuery>, GetDevicesByUserAccountQueryValidator>();
        services.AddScoped<IValidator<UpdateDeviceCommand>, UpdateDeviceCommandValidator>();
        services.AddScoped<IValidator<ChangeDeviceStatusCommand>, ChangeDeviceStatusCommandValidator>();
        services.AddScoped<IValidator<RecordLocationPointCommand>, RecordLocationPointCommandValidator>();
        services.AddScoped<IValidator<GetLastLocationQuery>, GetLastLocationQueryValidator>();
        services.AddScoped<IValidator<GetLocationHistoryQuery>, GetLocationHistoryQueryValidator>();
        services.AddScoped<IValidator<GetDeviceTrackingStatusQuery>, GetDeviceTrackingStatusQueryValidator>();
        services.AddScoped<IValidator<GetMyTrackedDevicesQuery>, GetMyTrackedDevicesQueryValidator>();
        services.AddScoped<IValidator<CreateUserAccountCommand>, CreateUserAccountCommandValidator>();
        services.AddScoped<IValidator<GetUserAccountsQuery>, GetUserAccountsQueryValidator>();
        services.AddScoped<IValidator<UpdateUserAccountCommand>, UpdateUserAccountCommandValidator>();
        services.AddScoped<IValidator<DeactivateUserAccountCommand>, DeactivateUserAccountCommandValidator>();

        return services;
    }
}
