using ClienteOrders.Application.Customers.DTOs;

namespace ClienteOrders.Application.Customers.Queries.GetById;

public interface IGetCustomerByIdQueryHandler
{
    Task<CustomerDto> HandleAsync(
        GetCustomerByIdQuery query,
        CancellationToken cancellationToken = default);
}
