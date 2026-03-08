using System.Diagnostics;

namespace WebService.Middleware;

public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _logger;

    public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        // Перехватываем поток ответа для измерения времени
        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        try
        {
            await _next(context);

            stopwatch.Stop();

            // Логируем время
            _logger.LogInformation("Request {RequestId} took {ElapsedMs}ms",
                context.TraceIdentifier, stopwatch.ElapsedMilliseconds);

            // Добавляем заголовок ТОЛЬКО если ответ ещё не начался
            if (!context.Response.HasStarted)
            {
                context.Response.Headers["X-Request-Time-Ms"] = stopwatch.ElapsedMilliseconds.ToString();
            }

            // Копируем ответ обратно
            responseBody.Seek(0, SeekOrigin.Begin);
            await responseBody.CopyToAsync(originalBodyStream);
        }
        finally
        {
            context.Response.Body = originalBodyStream;
        }
    }
}