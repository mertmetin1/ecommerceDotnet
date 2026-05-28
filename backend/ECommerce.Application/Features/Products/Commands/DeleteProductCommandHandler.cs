using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common;
using ECommerce.Application.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Unit>
{
    private readonly IProductRepository _productRepository;
    private readonly ICacheService _cacheService;

    public DeleteProductCommandHandler(IProductRepository productRepository, ICacheService cacheService)
    {
        _productRepository = productRepository;
        _cacheService = cacheService;
    }

    public async Task<Unit> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id)
            ?? throw new NotFoundException("Product", request.Id);

        await _productRepository.DeleteAsync(product);
        await UpdateCatalogVersionAsync(cancellationToken);
        return Unit.Value;
    }

    private async Task UpdateCatalogVersionAsync(CancellationToken cancellationToken)
    {
        var currentVersion = await _cacheService.GetAsync<int?>(CacheKeys.CatalogVersion, cancellationToken) ?? 1;
        await _cacheService.SetAsync(CacheKeys.CatalogVersion, currentVersion + 1, TimeSpan.FromDays(7), cancellationToken);
    }
}
