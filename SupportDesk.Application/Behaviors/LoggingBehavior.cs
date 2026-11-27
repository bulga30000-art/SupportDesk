using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;
using SupportDesk.Application.Common;

namespace SupportDesk.Application.Behaviors;

public sealed class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger) => _logger = logger;

    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var started = Stopwatch.GetTimestamp();

        _logger.LogInformation("Handling {RequestName}", requestName);

        try
        {
            var response = await next();
            var elapsedMs = Stopwatch.GetElapsedTime(started).TotalMilliseconds;

            if (response is Result { IsFailure: true } failed)
                _logger.LogInformation(
                    "{RequestName} failed with {ErrorCode} ({ErrorType}) in {ElapsedMs} ms",
                    requestName, failed.Error!.Code, failed.Error.Type, elapsedMs);
            else
                _logger.LogInformation("Handled {RequestName} in {ElapsedMs} ms", requestName, elapsedMs);

            return response;
        }
        catch (Exception ex)
        {
            // من غير الـ exception نفسها: GlobalExceptionHandler هو اللي بيسجّل الـ stack trace للـ 500
            _logger.LogWarning("{RequestName} threw {ExceptionType} after {ElapsedMs} ms",
                requestName, ex.GetType().Name, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
            throw;
        }
    }
}