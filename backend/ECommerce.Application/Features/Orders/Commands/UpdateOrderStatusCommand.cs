using ECommerce.Application.Features.Orders.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands;

public record UpdateOrderStatusCommand(int OrderId, UpdateOrderStatusDto Dto) : IRequest<Unit>;