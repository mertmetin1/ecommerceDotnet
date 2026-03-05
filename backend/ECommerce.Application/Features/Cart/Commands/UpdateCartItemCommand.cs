using MediatR;

namespace ECommerce.Application.Features.Cart.Commands;

public record UpdateCartItemCommand(int UserId, int CartItemId, int Quantity) : IRequest<Unit>;
