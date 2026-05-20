namespace ClienteOrders.Application.Orders.DTOs;

public record OrderItemRequest(
    string ProductName,
    int Quantity,
    decimal UnitPrice);
