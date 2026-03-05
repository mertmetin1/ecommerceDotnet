using ECommerce.Application.Features.Cart.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Cart.Queries;

public record GetCartQuery(int UserId) : IRequest<CartDto>;
