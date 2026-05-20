using ClienteOrders.Application.Common.Exceptions;
using ClienteOrders.Application.Common.Interfaces;
using ClienteOrders.Application.Customers.DTOs;
using ClienteOrders.Domain.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using AppValidationException = ClienteOrders.Application.Common.Exceptions.ValidationException;

namespace ClienteOrders.Application.Customers.Commands.Create;

public class CreateCustomerCommandHandler : ICreateCustomerCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IValidator<CreateCustomerCommand> _validator;

    public CreateCustomerCommandHandler(
        IAppDbContext context,
        IValidator<CreateCustomerCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<CustomerDto> HandleAsync(
        CreateCustomerCommand command,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new AppValidationException(validationResult.Errors);
        }

        var email = Normalize(command.Email);
        var documentNumber = Normalize(command.DocumentNumber);

        await EnsureUniqueEmailAsync(email, cancellationToken);
        await EnsureUniqueDocumentNumberAsync(documentNumber, cancellationToken);

        var customer = new Customer
        {
            FirstName = command.FirstName.Trim(),
            LastName = command.LastName.Trim(),
            Email = email,
            Phone = command.Phone.Trim(),
            DocumentNumber = documentNumber,
            Address = string.IsNullOrWhiteSpace(command.Address) ? null : command.Address.Trim()
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync(cancellationToken);

        return customer.ToDto();
    }

    private async Task EnsureUniqueEmailAsync(string email, CancellationToken cancellationToken)
    {
        var emailExists = await _context.Customers
            .AnyAsync(customer => customer.Email == email, cancellationToken);

        if (emailExists)
        {
            throw new ConflictException("A customer with this email already exists.");
        }
    }

    private async Task EnsureUniqueDocumentNumberAsync(
        string documentNumber,
        CancellationToken cancellationToken)
    {
        var documentExists = await _context.Customers
            .AnyAsync(customer => customer.DocumentNumber == documentNumber, cancellationToken);

        if (documentExists)
        {
            throw new ConflictException("A customer with this document number already exists.");
        }
    }

    private static string Normalize(string value)
    {
        return value.Trim().ToLowerInvariant();
    }
}
