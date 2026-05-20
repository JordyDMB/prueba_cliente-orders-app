using ClienteOrders.Application.Orders.DTOs;

namespace ClienteOrders.Application.Orders.Queries.GetAll;

public interface IGetAllOrdersQueryHandler
{
    Task<IReadOnlyList<OrderDto>> HandleAsync(
        GetAllOrdersQuery query,
        CancellationToken cancellationToken = default);
}
