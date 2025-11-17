using Microsoft.AspNetCore.Http;
namespace InvoiceSystem.Middleware
{
    public class ApiKeyAuth
    {
        private readonly RequestDelegate _next;
        private const string APIKEY_HEADER = "X-API-KEY";

        public ApiKeyAuth(RequestDelegate next) => _next = next;

        public async Task Invoke(HttpContext context, IConfiguration config)
        {
            if (!context.Request.Headers.TryGetValue(APIKEY_HEADER, out var extractedKey))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("API Key missing");
                return;
            }

            var key = config.GetValue<string>("AppSettings:ApiKey");
            if (string.IsNullOrWhiteSpace(key) || !key.Equals(extractedKey))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Invalid API Key");
                return;
            }

            await _next(context);
        }
    }
}
