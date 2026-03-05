using ECommerce.Application.Features.Auth.Commands;
using FluentValidation;

namespace ECommerce.Application.Features.Auth.Validators;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Dto.FirstName)
            .NotEmpty().WithMessage("Ad boş olamaz.")
            .MaximumLength(50).WithMessage("Ad en fazla 50 karakter olabilir.");

        RuleFor(x => x.Dto.LastName)
            .NotEmpty().WithMessage("Soyad boş olamaz.");

        RuleFor(x => x.Dto.Email)
            .NotEmpty().WithMessage("Email boş olamaz.")
            .EmailAddress().WithMessage("Geçerli bir email adresi girin.");

        RuleFor(x => x.Dto.Password)
            .NotEmpty().WithMessage("Şifre boş olamaz.")
            .MinimumLength(8).WithMessage("Şifre en az 8 karakter olmalı.")
            .Matches("[A-Z]").WithMessage("En az bir büyük harf içermeli.")
            .Matches("[0-9]").WithMessage("En az bir rakam içermeli.");
    }
}
