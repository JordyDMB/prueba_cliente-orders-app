using ClienteOrders.Application.Common.Exceptions;
using ClienteOrders.Application.Common.Interfaces;
using ClienteOrders.Application.Orders.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ClienteOrders.Application.Orders.Commands.Complete;

public class CompleteOrderCommandHandler : ICompleteOrderCommandHandler
{
    private readonly IAppDbContext _context;

    public CompleteOrderCommandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<OrderDto> HandleAsync(
        CompleteOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        var order = await _context.Orders
            .Include(order => order.Customer)
            .Include(order => order.Items)
            .SingleOrDefaultAsync(order => order.Id == command.Id, cancellationToken);

        if (order is null)
        {
            throw new NotFoundException("Order", command.Id);
        }

        order.Complete();
        await _context.SaveChangesAsync(cancellationToken);

        return order.ToDto();
    }
}
