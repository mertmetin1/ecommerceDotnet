using ECommerce.Application.Features.Products.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands;

public record CreateProductCommand(CreateProductDto Dto) : IRequest<int>;
