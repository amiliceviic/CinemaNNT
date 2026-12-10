using FluentValidation;
using FluentValidation.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
        {
            var greske = new List<ValidationFailure>();

            foreach (var validator in _validators)
            {
                var rezultat = await validator.ValidateAsync(request, ct);
                greske.AddRange(rezultat.Errors);
            }

            if (greske.Count > 0)
            {
                throw new ValidationException(greske);
            }

            return await next();
        }
    }
}
