namespace ClienteOrders.Application.Customers.Commands.Update;

public record UpdateCustomerCommand(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string DocumentNumber,
    string? Address,
    bool IsActive);
