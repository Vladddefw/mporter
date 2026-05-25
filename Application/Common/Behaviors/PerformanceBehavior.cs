using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Common.Behaviors;

public class PerformanceBehavior<TRequest, TResponse>(
     ILogger<PerformanceBehavior<TRequest, TResponse>> logger)
: IPipelineBehavior<TRequest, TResponse>
     where TRequest : notnull
{
     public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
     {
          var stopwatch = Stopwatch.StartNew();

          var response = await next(cancellationToken);

          stopwatch.Stop();

          var elapsedMilliseconds = stopwatch.ElapsedMilliseconds;

          logger.LogInformation("Request {RequestName} took {ElapsedMilliseconds} ms", 
               typeof(TRequest).Name, elapsedMilliseconds);

          return response;
     }
}