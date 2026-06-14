using DissertationMeetings.Domain.Errors;
using FluentValidation;
using Mediator;

namespace DissertationMeetings.Application.Abstractions.Behavior;

internal sealed class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IBaseCommand
    where TResponse : class
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async ValueTask<TResponse> Handle(TRequest request, MessageHandlerDelegate<TRequest, TResponse> next, CancellationToken cancellationToken)
    {
        var context = new ValidationContext<TRequest>(request);

        var validationFailures = await Task.WhenAll(
            _validators.Select(validator => validator.ValidateAsync(context)));

        var errors = validationFailures
            .Where(validationResult => !validationResult.IsValid)
            .SelectMany(validationResult => validationResult.Errors)
            .Select(validationFailure => validationFailure.ErrorMessage)
            .ToArray();

        if (!errors.Any())
        {
            return await next(request, cancellationToken);
        }

        var validationErrorResult = CreateValidationErrorResult(errors);

        if (validationErrorResult is null)
        {
            throw new ApplicationException("Validation error without result response type");
        }

        return validationErrorResult;
    }

    private static TResponse? CreateValidationErrorResult(string[] errors)
    {
        var resultType = typeof(TResponse);

        var validationError = new ValidationError("One or more validation errors occurred", errors);

        return (TResponse?)Activator.CreateInstance(resultType, [validationError]);
    }
}
