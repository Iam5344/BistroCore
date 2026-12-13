namespace BistroCore.Api.Middleware;

public class LanguageValidationMiddleware
{
    private readonly RequestDelegate _next;
    private static readonly HashSet<string> SupportedLanguages = new(StringComparer.OrdinalIgnoreCase)
    {
        "uk", "en", "ru", "*"
    };

    public LanguageValidationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue("Accept-Language", out var langHeader)
            && !string.IsNullOrWhiteSpace(langHeader))
        {
            var primary = langHeader.ToString().Split(',')[0].Split(';')[0].Trim();
            var shortCode = primary.Split('-')[0];
            if (!string.IsNullOrWhiteSpace(shortCode) && !SupportedLanguages.Contains(shortCode))
            {
                context.Response.StatusCode = StatusCodes.Status406NotAcceptable;
                await context.Response.WriteAsync($"Language '{primary}' is not supported. Use uk, en, or ru.");
                return;
            }
        }

        await _next(context);
    }
}
