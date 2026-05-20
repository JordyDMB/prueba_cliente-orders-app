using ClienteOrders.Domain.Entities;

namespace ClienteOrders.Application.Orders.DTOs;

public static class OrderMappingExtensions
{
    public static OrderDto ToDto(this Order order)
    {
        return new OrderDto(
            order.Id,
            order.OrderNumber,
            order.CustomerId,
            order.Customer.FullName,
            order.Status,
            order.Status.ToString(),
            order.OrderDate,
            order.TotalAmount,
            order.Notes,
            order.CompletedAt,
            order.CancelledAt,
            order.CreatedAt,
            order.UpdatedAt,
            order.Items
                .OrderBy(item => item.ProductName)
                .Select(item => new OrderItemDto(
                    item.Id,
                    item.ProductName,
                    item.Quantity,
                    item.UnitPrice,
                    item.Subtotal))
                .ToList());
    }
}
