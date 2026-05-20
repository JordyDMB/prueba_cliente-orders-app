namespace ClienteOrders.Application.Dashboard.DTOs;

public record DailyOrderActivityDto(
    DateTime Date,
    int OrdersCount,
    decimal TotalAmount);
