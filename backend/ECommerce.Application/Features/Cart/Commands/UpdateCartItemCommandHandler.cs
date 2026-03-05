using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Cart.Commands;

public class UpdateCartItemCommandHandler : IRequestHandler<UpdateCartItemCommand, Unit>
{
    private readonly ICartRepository _cartRepository;

    public UpdateCartItemCommandHandler(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task<Unit> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
    {
        var cart = await _cartRepository.GetByUserIdAsync(request.UserId)
            ?? throw new NotFoundException("Cart", request.UserId);

        var cartItem = cart.Items.FirstOrDefault(i => i.Id == request.CartItemId)
            ?? throw new NotFoundException("CartItem", request.CartItemId);

        if (request.Quantity <= 0)
        {
            cart.Items.Remove(cartItem);
            await _cartRepository.UpdateAsync(cart);
            return Unit.Value;
        }

        if (request.Quantity > cartItem.Product.Stock)
            throw new ValidationException(new[]
            {
                new FluentValidation.Results.ValidationFailure("Quantity", "Yetersiz stok.")
            });

        cartItem.Quantity = request.Quantity;
        await _cartRepository.UpdateAsync(cart);

        return Unit.Value;
    }
}
