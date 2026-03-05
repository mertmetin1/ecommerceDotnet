using ECommerce.Application.Features.Products.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries;

public record GetProductsQuery(
    int Page = 1,
    int PageSize = 10,
    string? Search = null,
    int? CategoryId = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    string? SortBy = null,
    string? SortOrder = null) : IRequest<PagedResultDto<ProductDto>>;
