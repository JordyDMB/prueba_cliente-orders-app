namespace ClienteOrders.Application.Customers.Commands.Delete;

public interface IDeleteCustomerCommandHandler
{
    Task HandleAsync(
        DeleteCustomerCommand command,
        CancellationToken cancellationToken = default);
}
