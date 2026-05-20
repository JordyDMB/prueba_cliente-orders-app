namespace ClienteOrders.Application.Orders.Commands.Delete;

public interface IDeleteOrderCommandHandler
{
    Task HandleAsync(
        DeleteOrderCommand command,
        CancellationToken cancellationToken = default);
}
