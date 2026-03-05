using ECommerce.Domain.Enums;

namespace ECommerce.Application.Features.Orders.DTOs;

public class OrderDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public string ShippingAddress { get; set; } = string.Empty;
    public List<OrderItemDto> OrderItems { get; set; } = new();
}
