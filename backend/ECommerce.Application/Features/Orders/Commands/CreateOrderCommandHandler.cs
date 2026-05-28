using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Events;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using FluentValidation.Results;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Unit>
{
    private readonly ICartRepository _cartRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IEventBus _eventBus;

    public CreateOrderCommandHandler(
        ICartRepository cartRepository,
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IEventBus eventBus)
    {
        _cartRepository = cartRepository;
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _eventBus = eventBus;
    }

    public async Task<Unit> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Dto.ShippingAddress))
            throw new ValidationException(new[]
            {
                new ValidationFailure("ShippingAddress", "Teslimat adresi boş olamaz.")
            });

        var cart = await _cartRepository.GetByUserIdAsync(request.UserId);
        if (cart is null || !cart.Items.Any())
            throw new ValidationException(new[]
            {
                new ValidationFailure("Cart", "Sepet boşken sipariş oluşturulamaz.")
            });

        foreach (var item in cart.Items)
        {
            if (item.Product.Stock < item.Quantity)
                throw new ValidationException(new[]
                {
                    new ValidationFailure("Stock", $"'{item.Product.Name}' ürünü için yetersiz stok.")
                });
        }

        var orderItems = cart.Items
            .Select(item => new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.Product.Price
            })
            .ToList();

        var order = new Order
        {
            UserId = request.UserId,
            ShippingAddress = request.Dto.ShippingAddress,
            Status = OrderStatus.Pending,
            TotalAmount = orderItems.Sum(i => i.UnitPrice * i.Quantity),
            OrderItems = orderItems
        };

        await _orderRepository.AddAsync(order);

        foreach (var item in cart.Items)
        {
            item.Product.Stock -= item.Quantity;
            await _productRepository.UpdateAsync(item.Product);
        }

        cart.Items.Clear();
        await _cartRepository.UpdateAsync(cart);

        var orderCreatedEvent = new OrderCreatedEvent(
            order.Id,
            order.UserId,
            order.TotalAmount,
            order.CreatedAt);

        await _eventBus.PublishAsync("order.created", orderCreatedEvent, cancellationToken);

        return Unit.Value;
    }
}