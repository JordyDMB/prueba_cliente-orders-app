using ClienteOrders.Application.Customers.DTOs;

namespace ClienteOrders.Application.Customers.Commands.Create;

public interface ICreateCustomerCommandHandler
{
    Task<CustomerDto> HandleAsync(
        CreateCustomerCommand command,
        CancellationToken cancellationToken = default);
}
