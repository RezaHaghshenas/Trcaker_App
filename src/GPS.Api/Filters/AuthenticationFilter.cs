using GPS.Application.Authentication;
using Microsoft.AspNetCore.Http;

namespace GPS.Api.Filters;

public sealed class AuthenticationFilter(SessionResolver sessionResolver) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var httpContext = context.HttpContext;
        var authHeader = httpContext.Request.Headers.Authorization.ToString();

        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return Results.Unauthorized();
        }

        var token = authHeader["Bearer ".Length..].Trim();
        if (string.IsNullOrWhiteSpace(token))
        {
            return Results.Unauthorized();
        }

        try
        {
            var sessionUser = await sessionResolver.ResolveAsync(token, httpContext.RequestAborted);
            
            // Store the authenticated user in Items for downstream usage
            httpContext.Items["CurrentUser"] = sessionUser;

            return await next(context);
        }
        catch (SubscriptionExpiredException)
        {
            return Results.Json(new { error = "SubscriptionExpired", message = "اشتراک شما به پایان رسیده است." }, statusCode: 403);
        }
        catch (UnauthorizedAccessException)
        {
            return Results.Unauthorized();
        }
    }
}
