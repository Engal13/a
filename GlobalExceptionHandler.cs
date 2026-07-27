using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;

namespace TechAir_Backend_API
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
            var TraceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;
            var exceptionMessage = exception.Message;
            logger.LogError(
                "Error Message: {exceptionMessage}, Time of occurrence {time}, TraceId{RequestId}",
                exceptionMessage, DateTime.UtcNow, TraceId);
            
            await Results.Problem(
                title: "An unexpected error ocurred",
                statusCode: StatusCodes.Status500InternalServerError,
                extensions: new Dictionary<string, object?>
                {
                    {"traceId", TraceId}
                }
            ).ExecuteAsync(httpContext);

            return true;
        }
    }
}