using ClienteOrders.Application.Orders.DTOs;

namespace ClienteOrders.Application.Orders.Commands.Create;

public record CreateOrderCommand(
    Guid CustomerId,
    DateTime? OrderDate,
    string? Notes,
    IReadOnlyList<OrderItemRequest> Items);
