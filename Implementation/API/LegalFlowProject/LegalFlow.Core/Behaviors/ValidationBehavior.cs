
//using LegalFlow.Core.CustomValidationExceptions;

//namespace LegalFlow.Core.Behaviors;

//public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
//       where TRequest : IRequest<TResponse>
//{
//    private readonly IEnumerable<IValidator<TRequest>> _validators;
//    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
//    {
//        _validators = validators;
//    }

//    public async Task<TResponse> Handle(
//        TRequest request,
//        RequestHandlerDelegate<TResponse> next,
//        CancellationToken cancellationToken)
//    {
//        if (_validators.Any())
//        {
//            var context = new ValidationContext<TRequest>(request);

//            var validationResults =
//                await Task.WhenAll(_validators.Select(v =>
//                     v.ValidateAsync(context, cancellationToken))
//                );

//            var failures =
//                validationResults
//                .SelectMany(r => r.Errors)
//                .Where(f => f != null)
//                .ToList();

//            if (failures.Count != 0)
//            {
//                var errors = failures
//                       .GroupBy(x => x.PropertyName)
//                       .ToDictionary(
//                           g => g.Key,
//                           g => g.Select(x => x.ErrorMessage)
//                                 .Distinct()
//                                 .ToList());

//                throw new CustomValidationException(errors);
//            }
//        }
//        return await next();
//    }

//}



namespace LegalFlow.Core.Behaviors;

using FluentValidation;
using MediatR;
using System.Net;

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
        if (!_validators.Any())
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken))
        );

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f != null)
            .ToList();

        if (failures.Count != 0)
        {
            var errorsBag = failures
                .GroupBy(x => x.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.ErrorMessage).Distinct().ToList()
                );

            var errorList = failures
                .Select(x => x.ErrorMessage)
                .Distinct()
                .ToList();

            // Create response instance matching TResponse type dynamically
            return CreateValidationFailureResponse(errorsBag, errorList);
        }

        return await next();
    }

    private static TResponse CreateValidationFailureResponse(
        Dictionary<string, List<string>> errorsBag,
        List<string> errorList)
    {
        var responseType = typeof(TResponse);

        // Check if TResponse is Response<T>
        if (responseType.IsGenericType && responseType.GetGenericTypeDefinition() == typeof(Response<>))
        {
            var responseInstance = Activator.CreateInstance(responseType);

            // Populate failure properties
            responseType.GetProperty(nameof(Response<object>.Succeeded))?.SetValue(responseInstance, false);
            responseType.GetProperty(nameof(Response<object>.StatusCode))?.SetValue(responseInstance, HttpStatusCode.BadRequest);
            responseType.GetProperty(nameof(Response<object>.Message))?.SetValue(responseInstance, "Validation failed.");
            responseType.GetProperty(nameof(Response<object>.ErrorsBag))?.SetValue(responseInstance, errorsBag);
            responseType.GetProperty(nameof(Response<object>.Errors))?.SetValue(responseInstance, errorList);

            return (TResponse)responseInstance!;
        }

        throw new InvalidOperationException($"ValidationBehavior expected TResponse to be of type Response<T>, but got {responseType.Name}.");
    }
}
