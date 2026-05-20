using ClienteOrders.Application.Common.Exceptions;
using ClienteOrders.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClienteOrders.Application.Orders.Commands.Delete;

public class DeleteOrderCommandHandler : IDeleteOrderCommandHandler
{
    private readonly IAppDbContext _context;

    public DeleteOrderCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task HandleAsync(
        DeleteOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        var order = await _context.Orders
            .Include(order => order.Items)
            .SingleOrDefaultAsync(order => order.Id == command.Id, cancellationToken);

        if (order is null)
        {
            throw new NotFoundException("Order", command.Id);
        }

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
