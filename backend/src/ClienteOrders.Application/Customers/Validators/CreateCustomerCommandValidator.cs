using ClienteOrders.Application.Customers.Commands.Create;
using FluentValidation;

namespace ClienteOrders.Application.Customers.Validators;

public class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerCommandValidator()
    {
        RuleFor(command => command.FirstName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(command => command.LastName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(command => command.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(command => command.Phone)
            .NotEmpty()
            .MaximumLength(30);

        RuleFor(command => command.DocumentNumber)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(command => command.Address)
            .MaximumLength(300);
    }
}
