using ClienteOrders.Application.Common.Exceptions;
using ClienteOrders.Application.Common.Interfaces;
using ClienteOrders.Application.Customers.Commands.Delete;
using ClienteOrders.Domain.Common;
using ClienteOrders.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace ClienteOrders.UnitTests.Application.Customers;

public class DeleteCustomerCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenCustomerExists_ShouldDeactivateCustomer()
    {
        await using var context = TestAppDbContext.Create();
        var customer = new Customer
        {
            Id = Guid.CreateVersion7(),
            FirstName = "Ana",
            LastName = "Mora",
            Email = "ana.mora@example.com",
            Phone = "0999999999",
            DocumentNumber = "0912345678",
            IsActive = true
        };
        context.Customers.Add(customer);
        await context.SaveChangesAsync();

        var handler = new DeleteCustomerCommandHandler(context);

        await handler.HandleAsync(new DeleteCustomerCommand(customer.Id));

        customer.IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task HandleAsync_WhenCustomerDoesNotExist_ShouldThrowNotFoundException()
    {
        await using var context = TestAppDbContext.Create();
        var handler = new DeleteCustomerCommandHandler(context);

        var act = () => handler.HandleAsync(new DeleteCustomerCommand(Guid.CreateVersion7()));

        await act.Should().ThrowAsync<NotFoundException>();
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
