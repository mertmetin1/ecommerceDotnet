using ECommerce.Application.Features.Orders.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries;

public record GetMyOrdersQuery(int UserId) : IRequest<List<OrderDto>>;