using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Enums;
using FluentValidation.Results;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands;

public class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand, Unit>
{
    private readonly IOrderRepository _orderRepository;

    public UpdateOrderStatusCommandHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<Unit> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId)
            ?? throw new NotFoundException("Order", request.OrderId);

        if (!Enum.TryParse<OrderStatus>(request.Dto.Status, true, out var status))
            throw new ValidationException(new[]
            {
                new ValidationFailure("Status", "Geçersiz sipariş durumu.")
            });

        order.Status = status;
        await _orderRepository.UpdateAsync(order);

        return Unit.Value;
    }
}