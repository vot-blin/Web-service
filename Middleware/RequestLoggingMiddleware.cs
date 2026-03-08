namespace WebService.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Генерируем уникальный ID запроса
        var requestId = Guid.NewGuid().ToString();
        context.TraceIdentifier = requestId;

        // Добавляем заголовок с ID запроса
        if (!context.Response.HasStarted)
        {
            context.Response.Headers["X-Request-ID"] = requestId;
        }

        // Логируем запрос
        _logger.LogInformation("Request {RequestId}: {Method} {Path} started at {Time}",
            requestId, context.Request.Method, context.Request.Path, DateTime.UtcNow);

        // Перехватываем ответ для логирования
        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        try
        {
            await _next(context);

            // Читаем ответ
            responseBody.Seek(0, SeekOrigin.Begin);
            var responseText = await new StreamReader(responseBody).ReadToEndAsync();
            responseBody.Seek(0, SeekOrigin.Begin);

            // Логируем завершение запроса
            _logger.LogInformation("Request {RequestId}: Completed with status {StatusCode} at {Time}",
                requestId, context.Response.StatusCode, DateTime.UtcNow);

            // Копируем обратно
            await responseBody.CopyToAsync(originalBodyStream);
        }
        finally
        {
            context.Response.Body = originalBodyStream;
        }
    }
}