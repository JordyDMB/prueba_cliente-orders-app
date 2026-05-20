using ClienteOrders.Application.Customers.DTOs;

namespace ClienteOrders.Application.Customers.Commands.Update;

public interface IUpdateCustomerCommandHandler
{
    Task<CustomerDto> HandleAsync(
        UpdateCustomerCommand command,
        CancellationToken cancellationToken = default);
}
