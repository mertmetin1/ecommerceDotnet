using MediatR;

namespace ECommerce.Application.Features.Cart.Commands;

public record RemoveFromCartCommand(int UserId, int CartItemId) : IRequest<Unit>;
