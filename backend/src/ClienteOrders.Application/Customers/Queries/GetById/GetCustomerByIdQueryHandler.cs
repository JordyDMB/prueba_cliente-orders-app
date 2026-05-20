using ClienteOrders.Application.Common.Exceptions;
using ClienteOrders.Application.Common.Interfaces;
using ClienteOrders.Application.Customers.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ClienteOrders.Application.Customers.Queries.GetById;

public class GetCustomerByIdQueryHandler : IGetCustomerByIdQueryHandler
{
    private readonly IAppDbContext _context;

    public GetCustomerByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerDto> HandleAsync(
        GetCustomerByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var customer = await _context.Customers
            .AsNoTracking()
            .SingleOrDefaultAsync(customer => customer.Id == query.Id, cancellationToken);

        if (customer is null)
        {
            throw new NotFoundException("Customer", query.Id);
        }

        return customer.ToDto();
    }
}
