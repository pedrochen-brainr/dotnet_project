namespace UserManagementAPI.Middleware;

public class AuthenticationMiddleware
{
    private const string ValidToken = "demo-token-123";
    private readonly RequestDelegate _next;

    public AuthenticationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var authHeader = context.Request.Headers.Authorization.FirstOrDefault();
        if (authHeader is null || !authHeader.StartsWith("Bearer ", StringComparison.Ordinal))
        {
            await WriteUnauthorized(context, "Unauthorized. Provide a valid Bearer token.");
            return;
        }

        var token = authHeader["Bearer ".Length..].Trim();
        if (token != ValidToken)
        {
            await WriteUnauthorized(context, "Unauthorized. Invalid token.");
            return;
        }

        await _next(context);
    }

    private static Task WriteUnauthorized(HttpContext context, string message)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";
        return context.Response.WriteAsync($$"""{"error":"{{message}}"}""");
    }
}
