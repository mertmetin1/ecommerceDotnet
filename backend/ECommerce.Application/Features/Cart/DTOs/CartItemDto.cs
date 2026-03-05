namespace ECommerce.Application.Features.Cart.DTOs;

public record CartItemDto(
    int Id,
    int ProductId,
    string ProductName,
    decimal ProductPrice,
    int Quantity,
    decimal Subtotal);
