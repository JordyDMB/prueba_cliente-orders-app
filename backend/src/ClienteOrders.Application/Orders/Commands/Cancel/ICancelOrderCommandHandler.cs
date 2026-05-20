using ClienteOrders.Application.Orders.DTOs;

namespace ClienteOrders.Application.Orders.Commands.Cancel;

public interface ICancelOrderCommandHandler
{
    Task<OrderDto> HandleAsync(
        CancelOrderCommand command,
        CancellationToken cancellationToken = default);
}
