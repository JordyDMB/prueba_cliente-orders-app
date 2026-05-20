using ClienteOrders.Application.Customers.DTOs;

namespace ClienteOrders.Application.Customers.Queries.GetAll;

public interface IGetAllCustomersQueryHandler
{
    Task<IReadOnlyList<CustomerDto>> HandleAsync(
        GetAllCustomersQuery query,
        CancellationToken cancellationToken = default);
}
