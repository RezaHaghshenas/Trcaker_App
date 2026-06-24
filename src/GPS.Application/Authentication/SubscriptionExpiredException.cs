namespace GPS.Application.Authentication;

public sealed class SubscriptionExpiredException : UnauthorizedAccessException
{
    public SubscriptionExpiredException() : base("Your subscription has expired. Please renew to continue using the application.")
    {
    }

    public SubscriptionExpiredException(string message) : base(message)
    {
    }
}
