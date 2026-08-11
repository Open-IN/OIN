namespace AiLearningPlatform.Api.Middleware;

/// <summary>
/// Validates X-Service-Token for system-only endpoints (AI review, next-task webhook).
/// </summary>
public class ServiceAuthMiddleware(RequestDelegate next, IConfiguration config)
{
    public async Task InvokeAsync(HttpContext context)
    {
        // placeholder — implement HMAC-SHA256 token validation here
        await next(context);
    }
}
