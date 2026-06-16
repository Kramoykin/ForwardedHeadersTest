using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto |
        ForwardedHeaders.XForwardedHost;

    // Только для диагностики: доверяем любому proxy, чтобы было видно,
    // как ASP.NET применяет X-Forwarded-* без настройки KnownProxies/KnownNetworks.
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

app.UseForwardedHeaders();

app.MapGet("/", (HttpContext context) =>
{
    var request = context.Request;
    var connection = context.Connection;

    return Results.Json(new
    {
        RemoteIpAddress = connection.RemoteIpAddress?.ToString(),
        Scheme = request.Scheme,
        Host = request.Host.ToString(),
        Headers = new
        {
            XForwardedFor = request.Headers["X-Forwarded-For"].ToString(),
            XRealIp = request.Headers["X-Real-IP"].ToString(),
            XForwardedProto = request.Headers["X-Forwarded-Proto"].ToString(),
            XForwardedHost = request.Headers["X-Forwarded-Host"].ToString(),
            UserAgent = request.Headers.UserAgent.ToString()
        }
    });
});

app.MapPost("/registration/student", (HttpContext context) =>
{
    var request = context.Request;
    var connection = context.Connection;
    var forwardedFor = request.Headers["X-Forwarded-For"].FirstOrDefault();
    var selectedIp = !string.IsNullOrWhiteSpace(forwardedFor)
        ? forwardedFor.Split(',')[0].Trim()
        : connection.RemoteIpAddress?.ToString() ?? "unknown";

    return Results.Json(new
    {
        SelectedIp = selectedIp,
        RemoteIpAddress = connection.RemoteIpAddress?.ToString(),
        XForwardedFor = request.Headers["X-Forwarded-For"].ToString(),
        XRealIp = request.Headers["X-Real-IP"].ToString(),
        UserAgent = request.Headers.UserAgent.ToString()
    });
});

app.Run();
