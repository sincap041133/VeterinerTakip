using System.Net;
using System.Text.Json;

namespace VeterinerTakip.Api.Middleware;

public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Geçersiz istek");
            await WriteJsonAsync(context, HttpStatusCode.BadRequest, ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Beklenmeyen hata");
            await WriteJsonAsync(context, HttpStatusCode.InternalServerError, "Sunucu hatası oluştu.");
        }
    }

    private static Task WriteJsonAsync(HttpContext context, HttpStatusCode status, string message)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)status;
        var payload = JsonSerializer.Serialize(new { error = message, statusCode = (int)status });
        return context.Response.WriteAsync(payload);
    }
}