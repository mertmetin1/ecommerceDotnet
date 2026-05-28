using AutoMapper;
using ECommerce.Application.Common;
using ECommerce.Application.Features.Products.DTOs;
using ECommerce.Application.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, PagedResultDto<ProductDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;
    private readonly ICacheService _cacheService;

    public GetProductsQueryHandler(IProductRepository productRepository, IMapper mapper, ICacheService cacheService)
    {
        _productRepository = productRepository;
        _mapper = mapper;
        _cacheService = cacheService;
    }

    public async Task<PagedResultDto<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize < 1 ? 10 : request.PageSize;

        var catalogVersion = await _cacheService.GetAsync<int?>(CacheKeys.CatalogVersion, cancellationToken) ?? 1;
        var cacheKey = CacheKeys.Products(
            catalogVersion,
            page,
            pageSize,
            request.Search,
            request.CategoryId,
            request.MinPrice,
            request.MaxPrice,
            request.SortBy,
            request.SortOrder);

        var cached = await _cacheService.GetAsync<PagedResultDto<ProductDto>>(cacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var (items, totalCount) = await _productRepository.GetPagedAsync(
            page,
            pageSize,
            request.Search,
            request.CategoryId,
            request.MinPrice,
            request.MaxPrice,
            request.SortBy,
            request.SortOrder);

        var mappedItems = _mapper.Map<IEnumerable<ProductDto>>(items);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        var response = new PagedResultDto<ProductDto>(mappedItems, totalCount, page, pageSize, totalPages);
        await _cacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(2), cancellationToken);

        return response;
    }
}
