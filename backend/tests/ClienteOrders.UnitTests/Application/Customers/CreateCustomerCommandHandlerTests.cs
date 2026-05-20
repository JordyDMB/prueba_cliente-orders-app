using ClienteOrders.Application.Common.Exceptions;
using ClienteOrders.Application.Common.Interfaces;
using ClienteOrders.Application.Customers.Commands.Create;
using ClienteOrders.Application.Customers.Validators;
using ClienteOrders.Domain.Common;
using ClienteOrders.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace ClienteOrders.UnitTests.Application.Customers;

public class CreateCustomerCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenCustomerIsValid_ShouldCreateCustomer()
    {
        await using var context = TestAppDbContext.Create();
        var handler = new CreateCustomerCommandHandler(
            context,
            new CreateCustomerCommandValidator());

        var result = await handler.HandleAsync(new CreateCustomerCommand(
            " Ana ",
            " Mora ",
            "ANA.MORA@EXAMPLE.COM ",
            "0999999999",
            " 0912345678 ",
            " Quito "));

        result.Id.Should().NotBeEmpty();
        result.FirstName.Should().Be("Ana");
        result.LastName.Should().Be("Mora");
        result.Email.Should().Be("ana.mora@example.com");
        result.DocumentNumber.Should().Be("0912345678");
        result.Address.Should().Be("Quito");
        result.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_WhenEmailAlreadyExists_ShouldThrowConflictException()
    {
        await using var context = TestAppDbContext.Create();
        context.Customers.Add(new Customer
        {
            Id = Guid.CreateVersion7(),
            FirstName = "Ana",
            LastName = "Mora",
            Email = "ana.mora@example.com",
            Phone = "0999999999",
            DocumentNumber = "0912345678"
        });
        await context.SaveChangesAsync();

        var handler = new CreateCustomerCommandHandler(
            context,
            new CreateCustomerCommandValidator());

        var act = () => handler.HandleAsync(new CreateCustomerCommand(
            "Luis",
            "Paz",
            "ana.mora@example.com",
            "0988888888",
            "1712345678",
            null));

        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage("A customer with this email already exists.");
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
