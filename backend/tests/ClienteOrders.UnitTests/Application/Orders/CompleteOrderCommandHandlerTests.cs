using ClienteOrders.Application.Common.Interfaces;
using ClienteOrders.Application.Orders.Commands.Complete;
using ClienteOrders.Domain.Common;
using ClienteOrders.Domain.Entities;
using ClienteOrders.Domain.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace ClienteOrders.UnitTests.Application.Orders;

public class CompleteOrderCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenOrderIsPending_ShouldCompleteOrder()
    {
        await using var context = TestAppDbContext.Create();
        var customer = new Customer
        {
            Id = Guid.CreateVersion7(),
            FirstName = "Ana",
            LastName = "Mora",
            Email = "ana.mora@example.com",
            Phone = "0999999999",
            DocumentNumber = "0912345678"
        };
        var order = new Order
        {
            Id = Guid.CreateVersion7(),
            OrderNumber = "ORD-2026-00001",
            CustomerId = customer.Id,
            Customer = customer,
            OrderDate = DateTime.UtcNow,
            Items =
            {
                new OrderItem { ProductName = "Keyboard", Quantity = 1, UnitPrice = 25.50m }
            }
        };
        order.RecalculateTotal();
        context.Customers.Add(customer);
        context.Orders.Add(order);
        await context.SaveChangesAsync();

        var handler = new CompleteOrderCommandHandler(context);

        var result = await handler.HandleAsync(new CompleteOrderCommand(order.Id));

        result.Status.Should().Be(OrderStatus.Completed);
        result.CompletedAt.Should().NotBeNull();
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
