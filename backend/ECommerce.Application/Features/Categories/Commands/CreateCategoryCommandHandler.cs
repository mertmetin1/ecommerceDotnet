using ECommerce.Application.Common;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using MediatR;

namespace ECommerce.Application.Features.Categories.Commands;

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, int>
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICacheService _cacheService;

    public CreateCategoryCommandHandler(ICategoryRepository categoryRepository, ICacheService cacheService)
    {
        _categoryRepository = categoryRepository;
        _cacheService = cacheService;
    }

    public async Task<int> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = new Category
        {
            Name = request.Dto.Name,
            Description = request.Dto.Description
        };

        await _categoryRepository.AddAsync(category);
        await UpdateCatalogVersionAsync(cancellationToken);
        return category.Id;
    }

    private async Task UpdateCatalogVersionAsync(CancellationToken cancellationToken)
    {
        var currentVersion = await _cacheService.GetAsync<int?>(CacheKeys.CatalogVersion, cancellationToken) ?? 1;
        await _cacheService.SetAsync(CacheKeys.CatalogVersion, currentVersion + 1, TimeSpan.FromDays(7), cancellationToken);
    }
}
