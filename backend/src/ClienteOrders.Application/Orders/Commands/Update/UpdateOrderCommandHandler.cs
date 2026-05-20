using ClienteOrders.Application.Common.Exceptions;
using ClienteOrders.Application.Common.Interfaces;
using ClienteOrders.Application.Orders.DTOs;
using ClienteOrders.Domain.Entities;
using ClienteOrders.Domain.Enums;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using AppValidationException = ClienteOrders.Application.Common.Exceptions.ValidationException;

namespace ClienteOrders.Application.Orders.Commands.Update;

public class UpdateOrderCommandHandler : IUpdateOrderCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IValidator<UpdateOrderCommand> _validator;

    public UpdateOrderCommandHandler(
        IAppDbContext context,
        IValidator<UpdateOrderCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<OrderDto> HandleAsync(
        UpdateOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new AppValidationException(validationResult.Errors);
        }

        var order = await _context.Orders
            .Include(order => order.Customer)
            .Include(order => order.Items)
            .SingleOrDefaultAsync(order => order.Id == command.Id, cancellationToken);

        if (order is null)
        {
            throw new NotFoundException("Order", command.Id);
        }

        if (order.Status != OrderStatus.Pending)
        {
            throw new InvalidOperationException("Only pending orders can be edited.");
        }

        var customer = await _context.Customers
            .SingleOrDefaultAsync(customer => customer.Id == command.CustomerId, cancellationToken);

        if (customer is null)
        {
            throw new NotFoundException("Customer", command.CustomerId);
        }

        if (!customer.IsActive)
        {
            throw new ConflictException("Inactive customers cannot receive orders.");
        }

        order.CustomerId = customer.Id;
        order.Customer = customer;
        order.OrderDate = command.OrderDate ?? order.OrderDate;
        order.Notes = string.IsNullOrWhiteSpace(command.Notes) ? null : command.Notes.Trim();
        order.Items.Clear();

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

        await _context.SaveChangesAsync(cancellationToken);

        return order.ToDto();
    }
}
