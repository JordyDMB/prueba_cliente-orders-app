using ClienteOrders.Application.Orders.DTOs;

namespace ClienteOrders.Application.Orders.Queries.GetById;

public interface IGetOrderByIdQueryHandler
{
    Task<OrderDto> HandleAsync(
        GetOrderByIdQuery query,
        CancellationToken cancellationToken = default);
}
