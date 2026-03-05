using MediatR;

namespace ECommerce.Application.Features.Products.Commands;

public record DeleteProductCommand(int Id) : IRequest<Unit>;
