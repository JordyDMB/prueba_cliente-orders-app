namespace ClienteOrders.Application.Customers.Commands.Create;

public record CreateCustomerCommand(
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string DocumentNumber,
    string? Address);
