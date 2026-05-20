using ClienteOrders.Application.Common.Exceptions;
using ClienteOrders.Application.Common.Interfaces;
using ClienteOrders.Application.Orders.Commands.Create;
using ClienteOrders.Application.Orders.DTOs;
using ClienteOrders.Application.Orders.Validators;
using ClienteOrders.Domain.Common;
using ClienteOrders.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace ClienteOrders.UnitTests.Application.Orders;

public class CreateOrderCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenOrderIsValid_ShouldCreateOrderWithCalculatedTotal()
    {
        await using var context = TestAppDbContext.Create();
        var customer = CreateCustomer();
        context.Customers.Add(customer);
        await context.SaveChangesAsync();

        var handler = new CreateOrderCommandHandler(context, new CreateOrderCommandValidator());

        var result = await handler.HandleAsync(new CreateOrderCommand(
            customer.Id,
            new DateTime(2026, 5, 19, 12, 0, 0, DateTimeKind.Utc),
            "First order",
            new List<OrderItemRequest>
            {
                new("Keyboard", 2, 25.50m),
                new("Mouse", 1, 19.99m)
            }));

        result.Id.Should().NotBeEmpty();
        result.OrderNumber.Should().Be("ORD-2026-00001");
        result.CustomerId.Should().Be(customer.Id);
        result.TotalAmount.Should().Be(70.99m);
        result.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task HandleAsync_WhenCustomerIsInactive_ShouldThrowConflictException()
    {
        await using var context = TestAppDbContext.Create();
        var customer = CreateCustomer(isActive: false);
        context.Customers.Add(customer);
        await context.SaveChangesAsync();

        var handler = new CreateOrderCommandHandler(context, new CreateOrderCommandValidator());

        var act = () => handler.HandleAsync(new CreateOrderCommand(
            customer.Id,
            null,
            null,
            new List<OrderItemRequest>
            {
                new("Keyboard", 1, 25.50m)
            }));

        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage("Inactive customers cannot receive new orders.");
    }

    private static Customer CreateCustomer(bool isActive = true)
    {
        return new Customer
        {
            Id = Guid.CreateVersion7(),
            FirstName = "Ana",
            LastName = "Mora",
            Email = "ana.mora@example.com",
            Phone = "0999999999",
            DocumentNumber = "0912345678",
            IsActive = isActive
        };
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
