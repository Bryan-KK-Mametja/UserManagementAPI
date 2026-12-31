namespace UserManagementAPI.Middleware;

internal sealed class RequestResponseLoggingMiddleware(
    RequestDelegate next,
    ILogger<RequestResponseLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var method = context.Request.Method;
        var path = context.Request.Path;

        logger.LogInformation("Incoming request {Method} {Path}", method, path);
        context.Response.OnStarting(() =>
        {
            logger.LogInformation(
                "Outgoing response {Method} {Path} {StatusCode}",
                method,
                path,
                context.Response.StatusCode);
            return Task.CompletedTask;
        });

        await next(context);
    }
}
