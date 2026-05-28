using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common;
using ECommerce.Application.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Unit>
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICacheService _cacheService;

    public UpdateProductCommandHandler(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        ICacheService cacheService)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _cacheService = cacheService;
    }

    public async Task<Unit> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id)
            ?? throw new NotFoundException("Product", request.Id);

        var category = await _categoryRepository.GetByIdAsync(request.Dto.CategoryId)
            ?? throw new NotFoundException("Category", request.Dto.CategoryId);

        product.Name = request.Dto.Name;
        product.Description = request.Dto.Description;
        product.Price = request.Dto.Price;
        product.Stock = request.Dto.Stock;
        product.ImageUrl = request.Dto.ImageUrl;
        product.CategoryId = category.Id;

        await _productRepository.UpdateAsync(product);
        await UpdateCatalogVersionAsync(cancellationToken);
        return Unit.Value;
    }

    private async Task UpdateCatalogVersionAsync(CancellationToken cancellationToken)
    {
        var currentVersion = await _cacheService.GetAsync<int?>(CacheKeys.CatalogVersion, cancellationToken) ?? 1;
        await _cacheService.SetAsync(CacheKeys.CatalogVersion, currentVersion + 1, TimeSpan.FromDays(7), cancellationToken);
    }
}
