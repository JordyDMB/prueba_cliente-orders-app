using ClienteOrders.Application.Common.Exceptions;
using ClienteOrders.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClienteOrders.Application.Customers.Commands.Delete;

public class DeleteCustomerCommandHandler : IDeleteCustomerCommandHandler
{
    private readonly IAppDbContext _context;

    public DeleteCustomerCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task HandleAsync(
        DeleteCustomerCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.Id == Guid.Empty)
        {
            throw new NotFoundException("Customer", command.Id);
        }

        var customer = await _context.Customers
            .SingleOrDefaultAsync(customer => customer.Id == command.Id, cancellationToken);

        if (customer is null)
        {
            throw new NotFoundException("Customer", command.Id);
        }

        if (!customer.IsActive)
        {
            return;
        }

        customer.IsActive = false;
        await _context.SaveChangesAsync(cancellationToken);
    }
}
