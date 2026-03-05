using ECommerce.Application.Features.Cart.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Cart.Commands;

public record AddToCartCommand(int UserId, AddToCartDto Dto) : IRequest<Unit>;
