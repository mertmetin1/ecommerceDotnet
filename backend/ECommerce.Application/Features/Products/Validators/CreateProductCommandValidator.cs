using ECommerce.Application.Features.Products.Commands;
using FluentValidation;

namespace ECommerce.Application.Features.Products.Validators;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Dto.Name)
            .NotEmpty().WithMessage("Ürün adı boş olamaz.")
            .MaximumLength(200).WithMessage("Ürün adı en fazla 200 karakter olabilir.");

        RuleFor(x => x.Dto.Price)
            .GreaterThan(0).WithMessage("Ürün fiyatı 0'dan büyük olmalı.");

        RuleFor(x => x.Dto.Stock)
            .GreaterThanOrEqualTo(0).WithMessage("Stok 0'dan küçük olamaz.");

        RuleFor(x => x.Dto.CategoryId)
            .GreaterThan(0).WithMessage("Geçerli bir kategori seçin.");
    }
}
