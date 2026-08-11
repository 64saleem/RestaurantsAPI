using Azure;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore.Diagnostics.Internal;


namespace Application.Behaviours
{
    ///FluentValidation.AspNetCore previously provided automatic model validation, but since it has been deprecated, 
    ///the same functionality can be implemented using a MediatR pipeline behavior.This approach ensures that every command 
    ///and query passing through the middleware pipeline is automatically validated.

   /// With this setup, your endpoints remain free of validation logic—the pipeline behavior intercepts each request,
   /// performs validation, and raises a validation exception if the request is invalid.A global exception handler then 
   /// translates the exception into a standardized Problem Details response.

    public class ValidationBehaviour<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : class
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            // Only validate if at least one validator exists for this request type.
            if (validators.Any())
            {
                var context = new ValidationContext<TRequest>(request);

                var results = await Task.WhenAll(
                    validators.Select(v => v.ValidateAsync(context, cancellationToken)));

                var failures = results
                    .SelectMany(r => r.Errors)
                    .Where(f => f is not null)
                    .ToList();

                if (failures.Count > 0)
                {
                    throw new ValidationException(failures);
                }
            }
                return await next(cancellationToken);
        }
    }
}
