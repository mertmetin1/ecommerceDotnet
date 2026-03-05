using MediatR;

namespace ECommerce.Application.Features.Categories.Commands;

public record DeleteCategoryCommand(int Id) : IRequest<Unit>;
