using FluentValidation;
using MediatR;
using ValidationException = JobClick.Application.Common.Exceptions.ValidationException;

namespace JobClick.Application.Common.Behaviors;

/// <summary>
/// MediatR pipeline step that runs all FluentValidation validators registered for
/// a request and throws a single <see cref="ValidationException"/> (→ HTTP 400 with
/// field-level errors) before the handler executes.
/// </summary>
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators) => _validators = validators;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);
            var results = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, ct)));
            var failures = results.SelectMany(r => r.Errors).Where(f => f is not null).ToList();

            if (failures.Count != 0)
            {
                var errors = failures
                    .GroupBy(f => f.PropertyName, f => f.ErrorMessage)
                    .ToDictionary(g => ToCamelCase(g.Key), g => g.Distinct().ToArray());
                throw new ValidationException(errors);
            }
        }

        return await next();
    }

    private static string ToCamelCase(string name) =>
        string.IsNullOrEmpty(name) || char.IsLower(name[0]) ? name : char.ToLowerInvariant(name[0]) + name[1..];
}
