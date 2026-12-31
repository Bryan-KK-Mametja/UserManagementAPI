using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace UserManagementAPI.Middleware;

internal sealed class ApiTokenAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly byte[] _sharedToken;
    private readonly ILogger<ApiTokenAuthenticationMiddleware> _logger;

    public ApiTokenAuthenticationMiddleware(
        RequestDelegate next,
        IConfiguration configuration,
        ILogger<ApiTokenAuthenticationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
        var sharedToken = configuration["Authentication:SharedToken"]
            ?? throw new InvalidOperationException("Authentication:SharedToken is not configured.");
        _sharedToken = Encoding.UTF8.GetBytes(sharedToken);
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var authorization = context.Request.Headers[HeaderNames.Authorization].ToString();
        if (!AuthenticationHeaderValue.TryParse(authorization, out var header)
            || !string.Equals(header.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase)
            || string.IsNullOrEmpty(header.Parameter)
            || !CryptographicOperations.FixedTimeEquals(
                _sharedToken,
                Encoding.UTF8.GetBytes(header.Parameter)))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.Headers.WWWAuthenticate = "Bearer";
            _logger.LogWarning(
                "Rejected request {Method} {Path} with response {StatusCode}",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode);
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Unauthorized",
                Detail = "A valid bearer token is required.",
                Instance = context.Request.Path
            }, context.RequestAborted);
            return;
        }

        await _next(context);
    }
}
