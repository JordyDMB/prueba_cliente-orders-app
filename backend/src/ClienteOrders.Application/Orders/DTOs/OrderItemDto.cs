namespace ClienteOrders.Application.Orders.DTOs;

public record OrderItemDto(
    Guid Id,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal Subtotal);
