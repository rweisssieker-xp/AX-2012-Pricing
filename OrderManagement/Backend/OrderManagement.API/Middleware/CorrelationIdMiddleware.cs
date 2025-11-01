using System.Diagnostics;

namespace OrderManagement.API.Middleware;

public class CorrelationIdMiddleware
{
    private const string HeaderName = "X-Correlation-ID";
    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        var correlationId = context.Request.Headers.TryGetValue(HeaderName, out var inbound) && !string.IsNullOrWhiteSpace(inbound)
            ? inbound.ToString()
            : Guid.NewGuid().ToString();

        context.Response.Headers[HeaderName] = correlationId;
        context.Items[HeaderName] = correlationId;

        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            using var activity = new Activity("HTTP").Start();
            activity?.AddTag("correlation.id", correlationId);
            await _next(context);
        }
    }
}

public static class LogContext
{
    private static readonly AsyncLocal<IDisposable?> CurrentScope = new();

    public static IDisposable PushProperty(string name, object? value)
    {
        // Minimal scope stub; Serilog enrichers will handle this when configured
        var scope = new DummyScope();
        CurrentScope.Value = scope;
        return scope;
    }

    private sealed class DummyScope : IDisposable
    {
        public void Dispose() { }
    }
}


