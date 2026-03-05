using ECommerce.Application.Features.Orders.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands;

public record CreateOrderCommand(int UserId, CreateOrderDto Dto) : IRequest<Unit>;