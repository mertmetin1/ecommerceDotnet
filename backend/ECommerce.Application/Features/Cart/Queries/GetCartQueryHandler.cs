using ECommerce.Application.Features.Cart.DTOs;
using ECommerce.Application.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Cart.Queries;

public class GetCartQueryHandler : IRequestHandler<GetCartQuery, CartDto>
{
    private readonly ICartRepository _cartRepository;

    public GetCartQueryHandler(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task<CartDto> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        var cart = await _cartRepository.GetByUserIdAsync(request.UserId);
        if (cart is null)
            return new CartDto(new List<CartItemDto>(), 0);

        var items = cart.Items
            .Select(i =>
            {
                var subtotal = i.Product.Price * i.Quantity;
                return new CartItemDto(
                    i.Id,
                    i.ProductId,
                    i.Product.Name,
                    i.Product.Price,
                    i.Quantity,
                    subtotal);
            })
            .ToList();

        var total = items.Sum(i => i.Subtotal);

        return new CartDto(items, total);
    }
}
