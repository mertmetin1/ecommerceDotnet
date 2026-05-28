using AutoMapper;
using ECommerce.Application.Common;
using ECommerce.Application.Features.Categories.DTOs;
using ECommerce.Application.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Categories.Queries;

public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, List<CategoryDto>>
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMapper _mapper;
    private readonly ICacheService _cacheService;

    public GetCategoriesQueryHandler(ICategoryRepository categoryRepository, IMapper mapper, ICacheService cacheService)
    {
        _categoryRepository = categoryRepository;
        _mapper = mapper;
        _cacheService = cacheService;
    }

    public async Task<List<CategoryDto>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        var catalogVersion = await _cacheService.GetAsync<int?>(CacheKeys.CatalogVersion, cancellationToken) ?? 1;
        var cacheKey = CacheKeys.Categories(catalogVersion);

        var cached = await _cacheService.GetAsync<List<CategoryDto>>(cacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var categories = await _categoryRepository.GetAllAsync();
        var response = _mapper.Map<List<CategoryDto>>(categories);

        await _cacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(10), cancellationToken);
        return response;
    }
}
