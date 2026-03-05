using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Interfaces;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Unit>
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public UpdateProductCommandHandler(IProductRepository productRepository, ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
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
        return Unit.Value;
    }
}
