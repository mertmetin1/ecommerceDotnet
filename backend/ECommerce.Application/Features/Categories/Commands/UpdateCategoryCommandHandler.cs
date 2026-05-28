using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common;
using ECommerce.Application.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Categories.Commands;

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, Unit>
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICacheService _cacheService;

    public UpdateCategoryCommandHandler(ICategoryRepository categoryRepository, ICacheService cacheService)
    {
        _categoryRepository = categoryRepository;
        _cacheService = cacheService;
    }

    public async Task<Unit> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(request.Id)
            ?? throw new NotFoundException("Category", request.Id);

        category.Name = request.Dto.Name;
        category.Description = request.Dto.Description;

        await _categoryRepository.UpdateAsync(category);
        await UpdateCatalogVersionAsync(cancellationToken);
        return Unit.Value;
    }

    private async Task UpdateCatalogVersionAsync(CancellationToken cancellationToken)
    {
        var currentVersion = await _cacheService.GetAsync<int?>(CacheKeys.CatalogVersion, cancellationToken) ?? 1;
        await _cacheService.SetAsync(CacheKeys.CatalogVersion, currentVersion + 1, TimeSpan.FromDays(7), cancellationToken);
    }
}
