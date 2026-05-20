namespace ClienteOrders.Application.Dashboard.DTOs;

public record DashboardStatisticsDto(
    int TotalOrders,
    int PendingOrders,
    int CompletedOrders,
    int CancelledOrders,
    int ActiveCustomers,
    decimal TotalAmount,
    IReadOnlyList<DailyOrderActivityDto> DailyActivity,
    IReadOnlyList<MonthlyOrderActivityDto> MonthlyActivity);
