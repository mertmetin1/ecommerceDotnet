using ECommerce.Application.Features.Categories.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Categories.Commands;

public record UpdateCategoryCommand(int Id, UpdateCategoryDto Dto) : IRequest<Unit>;
