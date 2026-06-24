using GPS.Application.Abstractions.Caching;
using GPS.Application.Abstractions.Notifications;
using GPS.Application.Abstractions.Persistence;
using GPS.Application.LocationPoints;
using GPS.Application.LocationPoints.Commands.RecordLocationPoint;
using GPS.Domain.Entities;
using NSubstitute;
using Xunit;

namespace GPS.Application.UnitTests.LocationPoints.Commands.RecordLocationPoint;

public sealed class RecordLocationPointCommandHandlerTests
{
    private readonly IDeviceRepository _deviceRepositoryMock;
    private readonly ILocationPointRepository _locationPointRepositoryMock;
    private readonly ICacheService _cacheServiceMock;
    private readonly ISignalRNotificationService _signalRNotificationServiceMock;
    private readonly RecordLocationPointCommandHandler _handler;

    public RecordLocationPointCommandHandlerTests()
    {
        _deviceRepositoryMock = Substitute.For<IDeviceRepository>();
        _locationPointRepositoryMock = Substitute.For<ILocationPointRepository>();
        _cacheServiceMock = Substitute.For<ICacheService>();
        _signalRNotificationServiceMock = Substitute.For<ISignalRNotificationService>();

        _handler = new RecordLocationPointCommandHandler(
            _deviceRepositoryMock,
            _locationPointRepositoryMock,
            _cacheServiceMock,
            _signalRNotificationServiceMock);
    }

    [Fact]
    public async Task Handle_ShouldReturnNull_WhenDeviceDoesNotExist()
    {
        // Arrange
        var command = new RecordLocationPointCommand(
            "non-existent-device",
            DateTimeOffset.UtcNow,
            35.6892m,
            51.3890m,
            50m,
            90m,
            1200m,
            8);

        _deviceRepositoryMock
            .GetByIdentifierWithUserAccountAsync(command.DeviceIdentifier, Arg.Any<CancellationToken>())
            .Returns((Device?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task Handle_ShouldRecordLocationAndCacheAndNotify_WhenDeviceExists()
    {
        // Arrange
        var userAccountId = Guid.NewGuid();
        var device = new Device
        {
            Id = Guid.NewGuid(),
            DeviceIdentifier = "test-device-123",
            UserAccountId = userAccountId
        };

        var command = new RecordLocationPointCommand(
            device.DeviceIdentifier,
            DateTimeOffset.UtcNow,
            35.6892m,
            51.3890m,
            60m,
            180m,
            1500m,
            9);

        _deviceRepositoryMock
            .GetByIdentifierWithUserAccountAsync(device.DeviceIdentifier, Arg.Any<CancellationToken>())
            .Returns(device);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(device.DeviceIdentifier, result.DeviceIdentifier);
        Assert.Equal(command.Latitude, result.Latitude);
        Assert.Equal(command.Longitude, result.Longitude);

        // Verify stored in DB
        await _locationPointRepositoryMock.Received(1).AddAsync(
            Arg.Is<LocationPoint>(lp => 
                lp.DeviceId == device.Id && 
                lp.Latitude == command.Latitude && 
                lp.Longitude == command.Longitude),
            Arg.Any<CancellationToken>());

        // Verify device last seen updated
        await _deviceRepositoryMock.Received(1).UpdateAsync(
            Arg.Is<Device>(d => d.Id == device.Id && d.LastSeenAt != null),
            Arg.Any<CancellationToken>());

        // Verify cached in Redis
        var expectedCacheKey = $"device:last-location:{device.DeviceIdentifier}";
        await _cacheServiceMock.Received(1).SetAsync(
            expectedCacheKey,
            Arg.Is<LocationPointDto>(dto => dto.DeviceIdentifier == device.DeviceIdentifier),
            Arg.Any<TimeSpan>(),
            Arg.Any<CancellationToken>());

        // Verify SignalR notification called
        await _signalRNotificationServiceMock.Received(1).NotifyLocationRecordedAsync(
            device.UserAccountId,
            device.DeviceIdentifier,
            Arg.Is<LocationPointDto>(dto => dto.DeviceIdentifier == device.DeviceIdentifier),
            Arg.Any<CancellationToken>());
    }
}
