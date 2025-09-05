using System.Net;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Serilog;

namespace Hypesoft.API.Middlewares;

public class ErrorHandlingMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext ctx, RequestDelegate next)
    {
        try
        {
            await next(ctx);
        }
        catch (ValidationException ex)
        {
            Log.Warning(ex, "Validation error");
            var details = new
            {
                type = "https://httpstatuses.com/400",
                title = "Validation error",
                status = (int)HttpStatusCode.BadRequest,
                errors = ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage })
            };
            ctx.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            await ctx.Response.WriteAsJsonAsync(details);
        }
        catch (KeyNotFoundException ex)
        {
            Log.Warning(ex, "Not found");
            var details = new { type = "https://httpstatuses.com/404", title = ex.Message, status = 404 };
            ctx.Response.StatusCode = 404;
            await ctx.Response.WriteAsJsonAsync(details);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Unhandled exception");
            var details = new { type = "https://httpstatuses.com/500", title = "Unexpected error", status = 500 };
            ctx.Response.StatusCode = 500;
            await ctx.Response.WriteAsJsonAsync(details);
        }
    }
}
