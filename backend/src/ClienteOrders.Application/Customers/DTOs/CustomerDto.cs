namespace ClienteOrders.Application.Customers.DTOs;

public record CustomerDto(
    Guid Id,
    string FirstName,
    string LastName,
    string FullName,
    string Email,
    string Phone,
    string DocumentNumber,
    string? Address,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt);
