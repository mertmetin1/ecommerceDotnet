using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using MediatR;

namespace ECommerce.Application.Features.Cart.Commands;

public class AddToCartCommandHandler : IRequestHandler<AddToCartCommand, Unit>
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public AddToCartCommandHandler(ICartRepository cartRepository, IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task<Unit> Handle(AddToCartCommand request, CancellationToken cancellationToken)
    {
        if (request.Dto.Quantity <= 0)
            throw new ValidationException(new[]
            {
                new FluentValidation.Results.ValidationFailure("Quantity", "Miktar 0'dan büyük olmalı.")
            });

        var product = await _productRepository.GetByIdAsync(request.Dto.ProductId)
            ?? throw new NotFoundException("Product", request.Dto.ProductId);

        var cart = await _cartRepository.GetByUserIdAsync(request.UserId);

        if (cart is null)
        {
            if (request.Dto.Quantity > product.Stock)
                throw new ValidationException(new[]
                {
                    new FluentValidation.Results.ValidationFailure("Quantity", "Yetersiz stok.")
                });

            cart = new ECommerce.Domain.Entities.Cart
            {
                UserId = request.UserId,
                Items = new List<ECommerce.Domain.Entities.CartItem>
                {
                    new()
                    {
                        ProductId = product.Id,
                        Quantity = request.Dto.Quantity
                    }
                }
            };

            await _cartRepository.AddAsync(cart);
            return Unit.Value;
        }

        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == product.Id);

        if (existingItem is null)
        {
            if (request.Dto.Quantity > product.Stock)
                throw new ValidationException(new[]
                {
                    new FluentValidation.Results.ValidationFailure("Quantity", "Yetersiz stok.")
                });

            cart.Items.Add(new ECommerce.Domain.Entities.CartItem
            {
                ProductId = product.Id,
                Quantity = request.Dto.Quantity
            });
        }
        else
        {
            var newQuantity = existingItem.Quantity + request.Dto.Quantity;
            if (newQuantity > product.Stock)
                throw new ValidationException(new[]
                {
                    new FluentValidation.Results.ValidationFailure("Quantity", "Yetersiz stok.")
                });

            existingItem.Quantity = newQuantity;
        }

        await _cartRepository.UpdateAsync(cart);
        return Unit.Value;
    }
}
