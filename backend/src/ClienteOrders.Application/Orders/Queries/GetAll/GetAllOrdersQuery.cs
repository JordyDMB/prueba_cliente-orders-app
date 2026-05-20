using ClienteOrders.Domain.Enums;

namespace ClienteOrders.Application.Orders.Queries.GetAll;

public record GetAllOrdersQuery(
    OrderStatus? Status,
    Guid? CustomerId,
    DateTime? DateFrom,
    DateTime? DateTo);
