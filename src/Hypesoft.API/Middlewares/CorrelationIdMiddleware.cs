using System.Diagnostics;
using Serilog;
using Serilog.Context;

namespace Hypesoft.API.Middlewares;

public class CorrelationIdMiddleware : IMiddleware
{
    private const string HeaderName = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext ctx, RequestDelegate next)
    {
        if (!ctx.Request.Headers.TryGetValue(HeaderName, out var cid) || string.IsNullOrWhiteSpace(cid))
        {
            cid = Activity.Current?.Id ?? Guid.NewGuid().ToString("N");
            ctx.Request.Headers[HeaderName] = cid!;
        }

        ctx.Response.Headers[HeaderName] = cid!;
        using (LogContext.PushProperty("CorrelationId", cid!.ToString()))
        {
            await next(ctx);
        }
    }
}
