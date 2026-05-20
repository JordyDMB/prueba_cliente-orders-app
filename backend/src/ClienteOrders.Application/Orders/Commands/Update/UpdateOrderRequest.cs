using ClienteOrders.Application.Orders.DTOs;

namespace ClienteOrders.Application.Orders.Commands.Update;

public record UpdateOrderRequest(
    Guid CustomerId,
    DateTime? OrderDate,
    string? Notes,
    IReadOnlyList<OrderItemRequest> Items);
