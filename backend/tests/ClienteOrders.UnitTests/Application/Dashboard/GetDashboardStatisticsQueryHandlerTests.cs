using ClienteOrders.Application.Common.Interfaces;
using ClienteOrders.Application.Dashboard.Queries.GetStatistics;
using ClienteOrders.Domain.Common;
using ClienteOrders.Domain.Entities;
using ClienteOrders.Domain.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace ClienteOrders.UnitTests.Application.Dashboard;

public class GetDashboardStatisticsQueryHandlerTests
{
    [Fact]
    public async Task HandleAsync_ShouldReturnOrderAndCustomerStatistics()
    {
        await using var context = TestAppDbContext.Create();
        var activeCustomer = CreateCustomer("active@example.com", "0912345678", isActive: true);
        var inactiveCustomer = CreateCustomer("inactive@example.com", "1712345678", isActive: false);
        context.Customers.AddRange(activeCustomer, inactiveCustomer);

        context.Orders.Add(CreateOrder(
            activeCustomer,
            OrderStatus.Pending,
            new DateTime(2026, 5, 19, 10, 0, 0, DateTimeKind.Utc),
            10m));
        context.Orders.Add(CreateOrder(
            activeCustomer,
            OrderStatus.Completed,
            new DateTime(2026, 5, 19, 11, 0, 0, DateTimeKind.Utc),
            20m));
        context.Orders.Add(CreateOrder(
            activeCustomer,
            OrderStatus.Cancelled,
            new DateTime(2026, 6, 1, 9, 0, 0, DateTimeKind.Utc),
            30m));

        await context.SaveChangesAsync();

        var handler = new GetDashboardStatisticsQueryHandler(context);

        var result = await handler.HandleAsync(new GetDashboardStatisticsQuery(null, null));

        result.TotalOrders.Should().Be(3);
        result.PendingOrders.Should().Be(1);
        result.CompletedOrders.Should().Be(1);
        result.CancelledOrders.Should().Be(1);
        result.ActiveCustomers.Should().Be(1);
        result.TotalAmount.Should().Be(60m);
        result.DailyActivity.Should().HaveCount(2);
        result.DailyActivity[0].OrdersCount.Should().Be(2);
        result.DailyActivity[0].TotalAmount.Should().Be(30m);
        result.MonthlyActivity.Should().HaveCount(2);
        result.MonthlyActivity[0].Label.Should().Be("2026-05");
        result.MonthlyActivity[0].TotalAmount.Should().Be(30m);
    }

    private static Customer CreateCustomer(string email, string documentNumber, bool isActive)
    {
        return new Customer
        {
            Id = Guid.CreateVersion7(),
            FirstName = "Test",
            LastName = "Customer",
            Email = email,
            Phone = "0999999999",
            DocumentNumber = documentNumber,
            IsActive = isActive
        };
    }

    private static Order CreateOrder(
        Customer customer,
        OrderStatus status,
        DateTime orderDate,
        decimal amount)
    {
        var order = new Order
        {
            Id = Guid.CreateVersion7(),
            OrderNumber = $"ORD-{orderDate.Year}-{Guid.CreateVersion7().ToString()[..5]}",
            CustomerId = customer.Id,
            Customer = customer,
            Status = status,
            OrderDate = orderDate,
            Items =
            {
                new OrderItem
                {
                    ProductName = "Item",
                    Quantity = 1,
                    UnitPrice = amount
                }
            }
        };

        order.RecalculateTotal();

        return order;
    }

    private sealed class TestAppDbContext : DbContext, IAppDbContext
    {
        private TestAppDbContext(DbContextOptions<TestAppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        public static TestAppDbContext Create()
        {
            var options = new DbContextOptionsBuilder<TestAppDbContext>()
                .UseInMemoryDatabase(Guid.CreateVersion7().ToString())
                .Options;

            return new TestAppDbContext(options);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyAuditInformation();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyAuditInformation()
        {
            var utcNow = DateTime.UtcNow;

            foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    if (entry.Entity.Id == Guid.Empty)
                    {
                        entry.Entity.Id = Guid.CreateVersion7();
                    }

                    entry.Entity.CreatedAt = utcNow;
                    entry.Entity.UpdatedAt = utcNow;
                }

                if (entry.State == EntityState.Modified)
                {
                    entry.Property(entity => entity.CreatedAt).IsModified = false;
                    entry.Entity.UpdatedAt = utcNow;
                }
            }
        }
    }
}
