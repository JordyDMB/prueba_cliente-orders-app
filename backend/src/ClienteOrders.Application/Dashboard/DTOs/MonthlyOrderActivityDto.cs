namespace ClienteOrders.Application.Dashboard.DTOs;

public record MonthlyOrderActivityDto(
    int Year,
    int Month,
    string Label,
    int OrdersCount,
    decimal TotalAmount);
