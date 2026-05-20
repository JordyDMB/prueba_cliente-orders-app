namespace ClienteOrders.Application.Dashboard.Queries.GetStatistics;

public record GetDashboardStatisticsQuery(
    DateTime? DateFrom,
    DateTime? DateTo);
