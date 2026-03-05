using ECommerce.Application.Features.Orders.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries;

public record GetAllOrdersQuery : IRequest<List<OrderDto>>;