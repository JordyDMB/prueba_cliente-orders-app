using ClienteOrders.Domain.Common;
using ClienteOrders.Domain.Enums;

namespace ClienteOrders.Domain.Entities;

public class Order : AuditableEntity
{
    public string OrderNumber { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public Customer Customer { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

    public void Complete()
    {
        if (Status == OrderStatus.Completed)
        {
            throw new InvalidOperationException("The order is already completed.");
        }

        if (Status == OrderStatus.Cancelled)
        {
            throw new InvalidOperationException("A cancelled order cannot be completed.");
        }

        Status = OrderStatus.Completed;
        CompletedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Cancelled)
        {
            throw new InvalidOperationException("The order is already cancelled.");
        }

        if (Status == OrderStatus.Completed)
        {
            throw new InvalidOperationException("A completed order cannot be cancelled.");
        }

        Status = OrderStatus.Cancelled;
        CancelledAt = DateTime.UtcNow;
    }

    public void RecalculateTotal()
    {
        TotalAmount = Items.Sum(item => item.Subtotal);
    }
}
