using ClienteOrders.Application.Orders.DTOs;

namespace ClienteOrders.Application.Orders.Commands.Complete;

public interface ICompleteOrderCommandHandler
{
    Task<OrderDto> HandleAsync(
        CompleteOrderCommand command,
        CancellationToken cancellationToken = default);
}
