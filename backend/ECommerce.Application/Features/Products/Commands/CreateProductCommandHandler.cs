using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICacheService _cacheService;

    public CreateProductCommandHandler(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        ICacheService cacheService)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _cacheService = cacheService;
    }

    public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(request.Dto.CategoryId)
            ?? throw new NotFoundException("Category", request.Dto.CategoryId);

        var product = new Product
        {
            Name = request.Dto.Name,
            Description = request.Dto.Description,
            Price = request.Dto.Price,
            Stock = request.Dto.Stock,
            ImageUrl = request.Dto.ImageUrl,
            CategoryId = category.Id
        };

        await _productRepository.AddAsync(product);
        await UpdateCatalogVersionAsync(cancellationToken);
        return product.Id;
    }

    private async Task UpdateCatalogVersionAsync(CancellationToken cancellationToken)
    {
        var currentVersion = await _cacheService.GetAsync<int?>(CacheKeys.CatalogVersion, cancellationToken) ?? 1;
        await _cacheService.SetAsync(CacheKeys.CatalogVersion, currentVersion + 1, TimeSpan.FromDays(7), cancellationToken);
    }
}
