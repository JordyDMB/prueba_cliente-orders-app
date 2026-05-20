using ClienteOrders.Application.Common.Exceptions;
using ClienteOrders.Application.Common.Interfaces;
using ClienteOrders.Application.Orders.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ClienteOrders.Application.Orders.Queries.GetById;

public class GetOrderByIdQueryHandler : IGetOrderByIdQueryHandler
{
    private readonly IAppDbContext _context;

    public GetOrderByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<OrderDto> HandleAsync(
        GetOrderByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .Include(order => order.Customer)
            .Include(order => order.Items)
            .SingleOrDefaultAsync(order => order.Id == query.Id, cancellationToken);

        if (order is null)
        {
            throw new NotFoundException("Order", query.Id);
        }

        return order.ToDto();
    }
}
