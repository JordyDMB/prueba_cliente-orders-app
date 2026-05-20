using ClienteOrders.Application.Common.Exceptions;
using ClienteOrders.Application.Common.Interfaces;
using ClienteOrders.Application.Orders.DTOs;
using ClienteOrders.Domain.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using AppValidationException = ClienteOrders.Application.Common.Exceptions.ValidationException;

namespace ClienteOrders.Application.Orders.Commands.Create;

public class CreateOrderCommandHandler : ICreateOrderCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IValidator<CreateOrderCommand> _validator;

    public CreateOrderCommandHandler(
        IAppDbContext context,
        IValidator<CreateOrderCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<OrderDto> HandleAsync(
        CreateOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new AppValidationException(validationResult.Errors);
        }

        var customer = await _context.Customers
            .SingleOrDefaultAsync(customer => customer.Id == command.CustomerId, cancellationToken);

        if (customer is null)
        {
            throw new NotFoundException("Customer", command.CustomerId);
        }

        if (!customer.IsActive)
        {
            throw new ConflictException("Inactive customers cannot receive new orders.");
        }

        var orderDate = command.OrderDate ?? DateTime.UtcNow;
        var order = new Order
        {
            OrderNumber = await GenerateOrderNumberAsync(orderDate, cancellationToken),
            CustomerId = customer.Id,
            Customer = customer,
            OrderDate = orderDate,
            Notes = string.IsNullOrWhiteSpace(command.Notes) ? null : command.Notes.Trim()
        };

        foreach (var item in command.Items)
        {
            order.Items.Add(new OrderItem
            {
                ProductName = item.ProductName.Trim(),
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            });
        }

        order.RecalculateTotal();

        _context.Orders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);

        return order.ToDto();
    }

    private async Task<string> GenerateOrderNumberAsync(
        DateTime orderDate,
        CancellationToken cancellationToken)
    {
        var year = orderDate.Year;
        var prefix = $"ORD-{year}-";
        var ordersInYear = await _context.Orders
            .CountAsync(order => order.OrderNumber.StartsWith(prefix), cancellationToken);

        return $"{prefix}{ordersInYear + 1:00000}";
    }
}
