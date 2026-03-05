using ECommerce.Application.Features.Categories.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Categories.Commands;

public record CreateCategoryCommand(CreateCategoryDto Dto) : IRequest<int>;
