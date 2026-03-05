using ECommerce.Application.Features.Orders.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries;

public record GetOrderByIdQuery(int UserId, int OrderId, bool IsAdmin) : IRequest<OrderDto>;