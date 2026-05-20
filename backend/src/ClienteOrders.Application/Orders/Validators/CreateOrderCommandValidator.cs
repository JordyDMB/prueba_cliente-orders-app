using ClienteOrders.Application.Orders.Commands.Create;
using ClienteOrders.Application.Orders.DTOs;
using FluentValidation;

namespace ClienteOrders.Application.Orders.Validators;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(command => command.CustomerId)
            .NotEmpty();

        RuleFor(command => command.Notes)
            .MaximumLength(1000);

        RuleFor(command => command.Items)
            .NotEmpty();

        RuleForEach(command => command.Items)
            .SetValidator(new OrderItemRequestValidator());
    }
}

public class OrderItemRequestValidator : AbstractValidator<OrderItemRequest>
{
    public OrderItemRequestValidator()
    {
        RuleFor(item => item.ProductName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(item => item.Quantity)
            .GreaterThan(0);

        RuleFor(item => item.UnitPrice)
            .GreaterThanOrEqualTo(0);
    }
}
