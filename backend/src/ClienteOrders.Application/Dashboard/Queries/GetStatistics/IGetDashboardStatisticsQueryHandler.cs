using ClienteOrders.Application.Dashboard.DTOs;

namespace ClienteOrders.Application.Dashboard.Queries.GetStatistics;

public interface IGetDashboardStatisticsQueryHandler
{
    Task<DashboardStatisticsDto> HandleAsync(
        GetDashboardStatisticsQuery query,
        CancellationToken cancellationToken = default);
}
