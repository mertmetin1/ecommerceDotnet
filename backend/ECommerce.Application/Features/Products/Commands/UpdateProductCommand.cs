using ECommerce.Application.Features.Products.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands;

public record UpdateProductCommand(int Id, UpdateProductDto Dto) : IRequest<Unit>;
