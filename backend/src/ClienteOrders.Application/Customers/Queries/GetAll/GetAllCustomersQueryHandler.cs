using ClienteOrders.Application.Common.Interfaces;
using ClienteOrders.Application.Customers.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ClienteOrders.Application.Customers.Queries.GetAll;

public class GetAllCustomersQueryHandler : IGetAllCustomersQueryHandler
{
    private readonly IAppDbContext _context;

    public GetAllCustomersQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CustomerDto>> HandleAsync(
        GetAllCustomersQuery query,
        CancellationToken cancellationToken = default)
    {
        var customersQuery = _context.Customers.AsNoTracking();

        if (!query.IncludeInactive)
        {
            customersQuery = customersQuery.Where(customer => customer.IsActive);
        }

        return await customersQuery
            .OrderBy(customer => customer.LastName)
            .ThenBy(customer => customer.FirstName)
            .Select(customer => customer.ToDto())
            .ToListAsync(cancellationToken);
    }
}
