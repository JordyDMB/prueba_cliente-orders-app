using ClienteOrders.Application.Common.Exceptions;
using ClienteOrders.Application.Common.Interfaces;
using ClienteOrders.Application.Customers.DTOs;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using AppValidationException = ClienteOrders.Application.Common.Exceptions.ValidationException;

namespace ClienteOrders.Application.Customers.Commands.Update;

public class UpdateCustomerCommandHandler : IUpdateCustomerCommandHandler
{
    private readonly IAppDbContext _context;
    private readonly IValidator<UpdateCustomerCommand> _validator;

    public UpdateCustomerCommandHandler(
        IAppDbContext context,
        IValidator<UpdateCustomerCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<CustomerDto> HandleAsync(
        UpdateCustomerCommand command,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            throw new AppValidationException(validationResult.Errors);
        }

        var customer = await _context.Customers
            .SingleOrDefaultAsync(customer => customer.Id == command.Id, cancellationToken);

        if (customer is null)
        {
            throw new NotFoundException("Customer", command.Id);
        }

        var email = Normalize(command.Email);
        var documentNumber = Normalize(command.DocumentNumber);

        await EnsureUniqueEmailAsync(command.Id, email, cancellationToken);
        await EnsureUniqueDocumentNumberAsync(command.Id, documentNumber, cancellationToken);

        customer.FirstName = command.FirstName.Trim();
        customer.LastName = command.LastName.Trim();
        customer.Email = email;
        customer.Phone = command.Phone.Trim();
        customer.DocumentNumber = documentNumber;
        customer.Address = string.IsNullOrWhiteSpace(command.Address) ? null : command.Address.Trim();
        customer.IsActive = command.IsActive;

        await _context.SaveChangesAsync(cancellationToken);

        return customer.ToDto();
    }

    private async Task EnsureUniqueEmailAsync(
        Guid customerId,
        string email,
        CancellationToken cancellationToken)
    {
        var emailExists = await _context.Customers
            .AnyAsync(customer => customer.Id != customerId && customer.Email == email, cancellationToken);

        if (emailExists)
        {
            throw new ConflictException("A customer with this email already exists.");
        }
    }

    private async Task EnsureUniqueDocumentNumberAsync(
        Guid customerId,
        string documentNumber,
        CancellationToken cancellationToken)
    {
        var documentExists = await _context.Customers
            .AnyAsync(
                customer => customer.Id != customerId && customer.DocumentNumber == documentNumber,
                cancellationToken);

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
