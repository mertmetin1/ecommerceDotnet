using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common;
using ECommerce.Application.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Categories.Commands;

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, Unit>
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICacheService _cacheService;

    public DeleteCategoryCommandHandler(ICategoryRepository categoryRepository, ICacheService cacheService)
    {
        _categoryRepository = categoryRepository;
        _cacheService = cacheService;
    }

    public async Task<Unit> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(request.Id)
            ?? throw new NotFoundException("Category", request.Id);

        await _categoryRepository.DeleteAsync(category);
        await UpdateCatalogVersionAsync(cancellationToken);
        return Unit.Value;
    }

    private async Task UpdateCatalogVersionAsync(CancellationToken cancellationToken)
    {
        var currentVersion = await _cacheService.GetAsync<int?>(CacheKeys.CatalogVersion, cancellationToken) ?? 1;
        await _cacheService.SetAsync(CacheKeys.CatalogVersion, currentVersion + 1, TimeSpan.FromDays(7), cancellationToken);
    }
}
