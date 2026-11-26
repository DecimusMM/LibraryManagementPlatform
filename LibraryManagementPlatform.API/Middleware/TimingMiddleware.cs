using System.Diagnostics;

namespace LibraryManagementPlatform.API.Middleware;

public class TimingMiddleware
{
    private readonly RequestDelegate _next;

    public TimingMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
            var stopwatch = Stopwatch.StartNew();
            //Callback
            /* A callback is a piece of code (usually a function) that you hand to someone else so they can run it later,
             at the right moment, instead of you running it yourself.*/
            context.Response.OnStarting(() =>
            {
                stopwatch.Stop();
                context.Response.Headers["X-Response-Time-Ms"] = stopwatch.ElapsedMilliseconds.ToString();
                return Task.CompletedTask;
            });
            await _next(context);
    }
}