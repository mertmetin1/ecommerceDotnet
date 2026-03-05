using FluentValidation.Results;

namespace ECommerce.Application.Common.Exceptions;

public class ValidationException : Exception
{
    public List<string> Errors { get; }

    public ValidationException(IEnumerable<ValidationFailure> failures)
        : base("Doğrulama hatası oluştu.")
    {
        Errors = failures.Select(f => f.ErrorMessage).ToList();
    }
}
