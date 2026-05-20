using ClienteOrders.Application.Common.Interfaces;
using ClienteOrders.Application.Orders.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ClienteOrders.Application.Orders.Queries.GetAll;

public class GetAllOrdersQueryHandler : IGetAllOrdersQueryHandler
{
    private readonly IAppDbContext _context;

    public GetAllOrdersQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<OrderDto>> HandleAsync(
        GetAllOrdersQuery query,
        CancellationToken cancellationToken = default)
    {
        var ordersQuery = _context.Orders
            .AsNoTracking()
            .Include(order => order.Customer)
            .Include(order => order.Items)
            .AsQueryable();

        if (query.Status.HasValue)
        {
            ordersQuery = ordersQuery.Where(order => order.Status == query.Status.Value);
        }

        if (query.CustomerId.HasValue)
        {
            ordersQuery = ordersQuery.Where(order => order.CustomerId == query.CustomerId.Value);
        }

        if (query.DateFrom.HasValue)
        {
            ordersQuery = ordersQuery.Where(order => order.OrderDate >= query.DateFrom.Value);
        }

        if (query.DateTo.HasValue)
        {
            ordersQuery = ordersQuery.Where(order => order.OrderDate <= query.DateTo.Value);
        }

        var orders = await ordersQuery
            .OrderByDescending(order => order.OrderDate)
            .ThenByDescending(order => order.CreatedAt)
            .ToListAsync(cancellationToken);

        return orders.Select(order => order.ToDto()).ToList();
    }
}
