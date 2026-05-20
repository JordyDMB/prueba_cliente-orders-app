using ClienteOrders.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClienteOrders.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(customer => customer.Id);
        builder.Property(customer => customer.Id).ValueGeneratedNever();

        builder.Property(customer => customer.FirstName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(customer => customer.LastName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(customer => customer.Email)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(customer => customer.Phone)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(customer => customer.DocumentNumber)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(customer => customer.Address)
            .HasMaxLength(300);

        builder.Property(customer => customer.IsActive)
            .HasDefaultValue(true)
            .IsRequired();

        builder.Ignore(customer => customer.FullName);

        builder.HasIndex(customer => customer.Email)
            .IsUnique()
            .HasDatabaseName("UQ_Customers_Email");

        builder.HasIndex(customer => customer.DocumentNumber)
            .IsUnique()
            .HasDatabaseName("UQ_Customers_Document");

        builder.HasIndex(customer => customer.IsActive)
            .HasDatabaseName("IX_Customers_IsActive");
    }
}
