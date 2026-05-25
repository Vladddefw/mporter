using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Common.Behaviors;

public class ExceptionBehavior<TRequest, TResponse>
    (ILogger<ExceptionBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where  TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        try
        {
            return await next(cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Unhandled exception for request {RequestName}. Payload: {@Request}",
                typeof(TRequest).Name,
                request);

            throw;
        }
    }
}