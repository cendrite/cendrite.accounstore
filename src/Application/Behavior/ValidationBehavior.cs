using Domain.Common;
using FluentValidation;
using Mediator;
using Microsoft.Extensions.Logging;

namespace Application.Behavior;

public class ValidationBehavior<TRequest, TResponse>(
    ILogger<ValidationBehavior<TRequest, TResponse>> logger,
    IValidator<TRequest>? validator = null)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull, IMessage
    where TResponse : Result
{
    public async ValueTask<TResponse> Handle(TRequest request, MessageHandlerDelegate<TRequest, TResponse> next,
        CancellationToken cancellationToken)
    {
        if (validator is null)
            return await next(request, cancellationToken);

        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (validationResult.IsValid)
            return await next(request, cancellationToken);

        var errorMessage = string.Join("; ", validationResult.Errors.Select(e => $"{e.ErrorMessage} ({e.PropertyName})"));

        logger.LogWarning("Validation failed for {RequestType}: {ErrorMessage}", typeof(TRequest).Name, errorMessage);

        return ResultFactory.Fail<TResponse>(Error.Validation("Validation failed: " + errorMessage));
    }
}
