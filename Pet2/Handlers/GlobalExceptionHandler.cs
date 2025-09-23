using Microsoft.AspNetCore.Diagnostics;

namespace Pet2.Handlers
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> logger;
        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            this.logger = logger;
        }
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            logger.LogError($"Exception! {exception}");
            await httpContext.Response.WriteAsync($"Exception! {exception.Message}");
            return true;
        }
    }
}
