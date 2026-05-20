using ClienteOrders.Application.Orders.Commands.Update;
using FluentValidation;

namespace ClienteOrders.Application.Orders.Validators;

public class UpdateOrderCommandValidator : AbstractValidator<UpdateOrderCommand>
{
    public UpdateOrderCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotEmpty();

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
