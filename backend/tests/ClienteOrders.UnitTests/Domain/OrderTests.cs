using ClienteOrders.Domain.Entities;
using ClienteOrders.Domain.Enums;
using FluentAssertions;

namespace ClienteOrders.UnitTests.Domain;

public class OrderTests
{
    [Fact]
    public void RecalculateTotal_ShouldSumItemSubtotals()
    {
        var order = new Order
        {
            Items =
            {
                new OrderItem { ProductName = "Keyboard", Quantity = 2, UnitPrice = 25.50m },
                new OrderItem { ProductName = "Mouse", Quantity = 1, UnitPrice = 19.99m }
            }
        };

        order.RecalculateTotal();

        order.TotalAmount.Should().Be(70.99m);
    }

    [Fact]
    public void Complete_WhenPending_ShouldSetCompletedStatusAndTimestamp()
    {
        var order = new Order();

        order.Complete();

        order.Status.Should().Be(OrderStatus.Completed);
        order.CompletedAt.Should().NotBeNull();
    }

    [Fact]
    public void Cancel_WhenOrderIsCompleted_ShouldThrow()
    {
        var order = new Order();
        order.Complete();

        var act = () => order.Cancel();

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("A completed order cannot be cancelled.");
    }
}
