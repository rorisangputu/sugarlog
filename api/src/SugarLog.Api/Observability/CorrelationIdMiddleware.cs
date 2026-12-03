using System.Diagnostics;

namespace SugarLog.Api.Observability;

public sealed class CorrelationIdMiddleware(
    RequestDelegate next,
    ILogger<CorrelationIdMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId =
            Activity.Current?.TraceId.ToString() ??
            context.TraceIdentifier;

        context.Response.Headers["X-Correlation-ID"] = correlationId;

        var startedAt = Stopwatch.GetTimestamp();

        using (logger.BeginScope(
            new Dictionary<string, object>
            {
                ["CorrelationId"] = correlationId
            }))
        {
            try
            {
                await next(context);
            }
            finally
            {
                var elapsedMilliseconds =
                    Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds;

                logger.LogInformation(
                    "Request completed with status code {StatusCode} in {ElapsedMilliseconds} ms",
                    context.Response.StatusCode,
                    elapsedMilliseconds);
            }
        }
    }
}
