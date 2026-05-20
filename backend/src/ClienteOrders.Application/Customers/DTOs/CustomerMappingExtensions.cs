using ClienteOrders.Domain.Entities;

namespace ClienteOrders.Application.Customers.DTOs;

public static class CustomerMappingExtensions
{
    public static CustomerDto ToDto(this Customer customer)
    {
        return new CustomerDto(
            customer.Id,
            customer.FirstName,
            customer.LastName,
            customer.FullName,
            customer.Email,
            customer.Phone,
            customer.DocumentNumber,
            customer.Address,
            customer.IsActive,
            customer.CreatedAt,
            customer.UpdatedAt);
    }
}
