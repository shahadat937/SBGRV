using MediatR;
using Microsoft.Extensions.Logging;
using SBGRV.Application.Responses;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace SBGRV.Application.Behaviors
{
    public class ExceptionHandlingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    {
        private readonly ILogger<ExceptionHandlingBehavior<TRequest, TResponse>> _logger;

        public ExceptionHandlingBehavior(ILogger<ExceptionHandlingBehavior<TRequest, TResponse>> logger)
        {
            _logger = logger;
        }

        public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
        {
            var requestName = typeof(TRequest).Name;
            var stopwatch = Stopwatch.StartNew();

            try
            {
                _logger.LogInformation("Starting handling {RequestName}", requestName);

                var response = await next();

                stopwatch.Stop();
                _logger.LogInformation("Completed handling {RequestName} in {ElapsedMilliseconds} ms", requestName, stopwatch.ElapsedMilliseconds);

                return response;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                var correlationId = Guid.NewGuid().ToString();
              
                _logger.LogError(ex, "Unhandled exception in {RequestName}. CorrelationId: {CorrelationId}. Duration: {ElapsedMilliseconds} ms",
                    requestName, correlationId, stopwatch.ElapsedMilliseconds);

                // Return default response if TResponse is BaseCommandResponse
                if (typeof(TResponse) == typeof(BaseCommandResponse))
                {
                    var errorResponse = new BaseCommandResponse
                    {
                        Success = false,
                        Message = ex.Message,
                        Errors = new List<string> { ex.InnerException?.Message ?? ex.Message }
                    };
                    return (TResponse)(object)errorResponse;
                }

                throw; // Re-throw for other cases
            }
        }
    }
}