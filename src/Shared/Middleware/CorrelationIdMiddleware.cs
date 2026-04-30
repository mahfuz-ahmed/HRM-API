using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using System;
using System.Threading.Tasks;

namespace Shared.Middleware
{
    public class CorrelationIdMiddleware
    {
        private readonly RequestDelegate _next;
        private const string CorrelationIdHeader = "X-Correlation-ID";

        public CorrelationIdMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!context.Request.Headers.TryGetValue(CorrelationIdHeader, out StringValues correlationId))
            {
                correlationId = Guid.NewGuid().ToString();
            }

            context.Response.Headers.TryAdd(CorrelationIdHeader, correlationId);

            // Add to Serilog LogContext if needed (requires Serilog integration in each API)
            // LogContext.PushProperty("CorrelationId", correlationId);

            await _next(context);
        }
    }
}
