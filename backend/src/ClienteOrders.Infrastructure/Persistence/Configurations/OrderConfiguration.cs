using ClienteOrders.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClienteOrders.Infrastructure.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");

        builder.HasKey(order => order.Id);
        builder.Property(order => order.Id).ValueGeneratedNever();

        builder.Property(order => order.OrderNumber)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(order => order.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(order => order.OrderDate)
            .IsRequired();

        builder.Property(order => order.TotalAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(order => order.Notes)
            .HasMaxLength(1000);

        builder.HasOne(order => order.Customer)
            .WithMany(customer => customer.Orders)
            .HasForeignKey(order => order.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(order => order.Items)
            .WithOne(item => item.Order)
            .HasForeignKey(item => item.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(order => order.OrderNumber)
            .IsUnique()
            .HasDatabaseName("UQ_Orders_OrderNumber");

        builder.HasIndex(order => order.Status)
            .HasDatabaseName("IX_Orders_Status");

        builder.HasIndex(order => order.OrderDate)
            .HasDatabaseName("IX_Orders_OrderDate");

        builder.HasIndex(order => new { order.CustomerId, order.Status })
            .HasDatabaseName("IX_Orders_CustomerId_Status");
    }
}
