namespace ECommerce.Application.Common.Events;

public record OrderCreatedEvent(
    int OrderId,
    int UserId,
    decimal TotalAmount,
    DateTime CreatedAt);