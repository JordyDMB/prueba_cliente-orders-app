using ClienteOrders.Application.Orders.DTOs;

namespace ClienteOrders.Application.Orders.Commands.Create;

public interface ICreateOrderCommandHandler
{
    Task<OrderDto> HandleAsync(
        CreateOrderCommand command,
        CancellationToken cancellationToken = default);
}
