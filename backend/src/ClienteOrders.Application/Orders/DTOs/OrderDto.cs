using ClienteOrders.Domain.Enums;

namespace ClienteOrders.Application.Orders.DTOs;

public record OrderDto(
    Guid Id,
    string OrderNumber,
    Guid CustomerId,
    string CustomerFullName,
    OrderStatus Status,
    string StatusName,
    DateTime OrderDate,
    decimal TotalAmount,
    string? Notes,
    DateTime? CompletedAt,
    DateTime? CancelledAt,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    IReadOnlyList<OrderItemDto> Items);
