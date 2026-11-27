using MediatR;
using SupportDesk.Application.Common;
using SupportDesk.Domain.Exceptions;

namespace SupportDesk.Application.Behaviors;

public sealed class DomainExceptionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : Result, IResultFactory<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        try
        {
            return await next();
        }
        catch (DomainException ex)
        {
            return TResponse.CreateFailure(Error.BusinessRule("Domain.RuleViolation", ex.Message));
        }
    }
}