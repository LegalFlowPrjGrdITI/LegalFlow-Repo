
using LegalFlow.Core.CustomValidationExceptions;

namespace LegalFlow.Core.Behaviors;

/*
 * this class is MediatR Pipeline Behavior
 * process : Request --> ValidationBehavior --> Handler --> Response
 * IPipelineBehavior<TRequest,TResponse> is a middleware inside MediatR
 */
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
       where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;
    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);

            var validationResults =
                await Task.WhenAll(_validators.Select(v =>
                     v.ValidateAsync(context, cancellationToken))
                );

            var failures =
                validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .ToList();

            if (failures.Count != 0)
            {
                var errors = failures
                       .GroupBy(x => x.PropertyName)
                       .ToDictionary(
                           g => g.Key,
                           g => g.Select(x => x.ErrorMessage)
                                 .Distinct()
                                 .ToList());

                //throw new CustomValidationException(errors);
            }
        }
        return await next();
    }

}

