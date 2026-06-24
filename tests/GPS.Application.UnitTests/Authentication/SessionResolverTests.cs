using GPS.Application.Abstractions.Caching;
using GPS.Application.Abstractions.Persistence;
using GPS.Application.Abstractions.Security;
using GPS.Application.Authentication;
using GPS.Domain.Entities;
using NSubstitute;
using Xunit;

namespace GPS.Application.UnitTests.Authentication;

public sealed class SessionResolverTests
{
    private readonly IUserSessionRepository _userSessionRepositoryMock;
    private readonly ITokenGenerator _tokenGeneratorMock;
    private readonly ICacheService _cacheServiceMock;
    private readonly SessionResolver _resolver;

    public SessionResolverTests()
    {
        _userSessionRepositoryMock = Substitute.For<IUserSessionRepository>();
        _tokenGeneratorMock = Substitute.For<ITokenGenerator>();
        _cacheServiceMock = Substitute.For<ICacheService>();

        _resolver = new SessionResolver(
            _userSessionRepositoryMock,
            _tokenGeneratorMock,
            _cacheServiceMock);
    }

    [Fact]
    public async Task ResolveAsync_ShouldReturnCachedUser_WhenSessionIsCached()
    {
        // Arrange
        var sessionToken = "valid-token";
        var tokenHash = "token-hash-123";
        var cacheKey = $"session:hash:{tokenHash}";
        var expectedUser = new SessionUser(Guid.NewGuid(), "Reza Haghshenas", "09123456789");

        _tokenGeneratorMock.Hash(sessionToken).Returns(tokenHash);
        _cacheServiceMock.GetAsync<SessionUser>(cacheKey, Arg.Any<CancellationToken>()).Returns(expectedUser);

        // Act
        var result = await _resolver.ResolveAsync(sessionToken, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedUser.UserAccountId, result.UserAccountId);
        Assert.Equal(expectedUser.FullName, result.FullName);
        Assert.Equal(expectedUser.MobileNumber, result.MobileNumber);

        // Verify database was NOT queried
        await _userSessionRepositoryMock.DidNotReceiveWithAnyArgs().GetActiveByTokenHashAsync(default!, default, default);
    }

    [Fact]
    public async Task ResolveAsync_ShouldQueryDbAndCache_WhenSessionIsNotCached()
    {
        // Arrange
        var sessionToken = "valid-token";
        var tokenHash = "token-hash-123";
        var cacheKey = $"session:hash:{tokenHash}";

        var userAccount = new UserAccount
        {
            Id = Guid.NewGuid(),
            FullName = "Reza Haghshenas",
            MobileNumber = "09123456789",
            IsActive = true,
            Subscriptions = new List<Subscription>
            {
                new Subscription
                {
                    Status = GPS.Domain.Enums.SubscriptionStatus.Active,
                    EndsAt = DateTimeOffset.UtcNow.AddYears(1)
                }
            }
        };

        var session = new UserSession
        {
            Id = Guid.NewGuid(),
            UserAccountId = userAccount.Id,
            UserAccount = userAccount,
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(2)
        };

        _tokenGeneratorMock.Hash(sessionToken).Returns(tokenHash);
        _cacheServiceMock.GetAsync<SessionUser>(cacheKey, Arg.Any<CancellationToken>()).Returns((SessionUser?)null);
        
        _userSessionRepositoryMock.GetActiveByTokenHashAsync(tokenHash, Arg.Any<DateTimeOffset>(), Arg.Any<CancellationToken>())
            .Returns(session);

        // Act
        var result = await _resolver.ResolveAsync(sessionToken, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(userAccount.Id, result.UserAccountId);
        Assert.Equal(userAccount.FullName, result.FullName);
        Assert.Equal(userAccount.MobileNumber, result.MobileNumber);

        // Verify database WAS queried
        await _userSessionRepositoryMock.Received(1).GetActiveByTokenHashAsync(tokenHash, Arg.Any<DateTimeOffset>(), Arg.Any<CancellationToken>());

        // Verify result WAS cached
        await _cacheServiceMock.Received(1).SetAsync(
            cacheKey,
            Arg.Is<SessionUser>(u => u.UserAccountId == userAccount.Id),
            Arg.Is<TimeSpan>(t => t == TimeSpan.FromMinutes(5)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ResolveAsync_ShouldThrowUnauthorized_WhenSessionNotFoundOrUserInactive()
    {
        // Arrange
        var sessionToken = "invalid-token";
        var tokenHash = "token-hash-invalid";
        var cacheKey = $"session:hash:{tokenHash}";

        _tokenGeneratorMock.Hash(sessionToken).Returns(tokenHash);
        _cacheServiceMock.GetAsync<SessionUser>(cacheKey, Arg.Any<CancellationToken>()).Returns((SessionUser?)null);

        _userSessionRepositoryMock.GetActiveByTokenHashAsync(tokenHash, Arg.Any<DateTimeOffset>(), Arg.Any<CancellationToken>())
            .Returns((UserSession?)null);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => 
            _resolver.ResolveAsync(sessionToken, CancellationToken.None));
    }

    [Fact]
    public async Task ResolveAsync_ShouldThrowSubscriptionExpiredException_WhenSubscriptionIsExpired()
    {
        // Arrange
        var sessionToken = "valid-token";
        var tokenHash = "token-hash-123";
        var cacheKey = $"session:hash:{tokenHash}";

        var userAccount = new UserAccount
        {
            Id = Guid.NewGuid(),
            FullName = "Reza Haghshenas",
            MobileNumber = "09123456789",
            IsActive = true,
            Subscriptions = new List<Subscription>
            {
                new Subscription
                {
                    Status = GPS.Domain.Enums.SubscriptionStatus.Active,
                    EndsAt = DateTimeOffset.UtcNow.AddMinutes(-5) // Expired 5 minutes ago
                }
            }
        };

        var session = new UserSession
        {
            Id = Guid.NewGuid(),
            UserAccountId = userAccount.Id,
            UserAccount = userAccount,
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(2)
        };

        _tokenGeneratorMock.Hash(sessionToken).Returns(tokenHash);
        _cacheServiceMock.GetAsync<SessionUser>(cacheKey, Arg.Any<CancellationToken>()).Returns((SessionUser?)null);
        
        _userSessionRepositoryMock.GetActiveByTokenHashAsync(tokenHash, Arg.Any<DateTimeOffset>(), Arg.Any<CancellationToken>())
            .Returns(session);

        // Act & Assert
        await Assert.ThrowsAsync<SubscriptionExpiredException>(() => 
            _resolver.ResolveAsync(sessionToken, CancellationToken.None));
    }
}
