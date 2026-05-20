using ClienteOrders.Application.Orders.DTOs;

namespace ClienteOrders.Application.Orders.Commands.Update;

public interface IUpdateOrderCommandHandler
{
    Task<OrderDto> HandleAsync(
        UpdateOrderCommand command,
        CancellationToken cancellationToken = default);
}
