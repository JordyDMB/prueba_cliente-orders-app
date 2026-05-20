namespace ClienteOrders.Application.Customers.Commands.Update;

public record UpdateCustomerRequest(
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string DocumentNumber,
    string? Address,
    bool IsActive);
