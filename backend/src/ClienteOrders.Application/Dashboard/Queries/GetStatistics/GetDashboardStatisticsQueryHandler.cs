using ClienteOrders.Application.Common.Exceptions;
using ClienteOrders.Application.Common.Interfaces;
using ClienteOrders.Application.Dashboard.DTOs;
using ClienteOrders.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClienteOrders.Application.Dashboard.Queries.GetStatistics;

public class GetDashboardStatisticsQueryHandler : IGetDashboardStatisticsQueryHandler
{
    private readonly IAppDbContext _context;

    public GetDashboardStatisticsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardStatisticsDto> HandleAsync(
        GetDashboardStatisticsQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query.DateFrom.HasValue && query.DateTo.HasValue && query.DateFrom > query.DateTo)
        {
            throw new ValidationException(new[]
            {
                new FluentValidation.Results.ValidationFailure(
                    nameof(query.DateFrom),
                    "DateFrom must be less than or equal to DateTo.")
            });
        }

        var ordersQuery = _context.Orders.AsNoTracking();

        if (query.DateFrom.HasValue)
        {
            ordersQuery = ordersQuery.Where(order => order.OrderDate >= query.DateFrom.Value);
        }

        if (query.DateTo.HasValue)
        {
            ordersQuery = ordersQuery.Where(order => order.OrderDate <= query.DateTo.Value);
        }

        var totalOrders = await ordersQuery.CountAsync(cancellationToken);
        var pendingOrders = await ordersQuery
            .CountAsync(order => order.Status == OrderStatus.Pending, cancellationToken);
        var completedOrders = await ordersQuery
            .CountAsync(order => order.Status == OrderStatus.Completed, cancellationToken);
        var cancelledOrders = await ordersQuery
            .CountAsync(order => order.Status == OrderStatus.Cancelled, cancellationToken);
        var totalAmount = await ordersQuery
            .SumAsync(order => (decimal?)order.TotalAmount, cancellationToken) ?? 0m;
        var activeCustomers = await _context.Customers
            .AsNoTracking()
            .CountAsync(customer => customer.IsActive, cancellationToken);

        var orderActivitySource = await ordersQuery
            .Select(order => new
            {
                order.OrderDate,
                order.TotalAmount
            })
            .ToListAsync(cancellationToken);

        var dailyActivity = orderActivitySource
            .GroupBy(order => order.OrderDate.Date)
            .Select(group => new DailyOrderActivityDto(
                group.Key,
                group.Count(),
                group.Sum(order => order.TotalAmount)))
            .OrderBy(activity => activity.Date)
            .ToList();

        var monthlyGroups = orderActivitySource
            .GroupBy(order => new { order.OrderDate.Year, order.OrderDate.Month })
            .Select(group => new
            {
                group.Key.Year,
                group.Key.Month,
                OrdersCount = group.Count(),
                TotalAmount = group.Sum(order => order.TotalAmount)
            })
            .OrderBy(activity => activity.Year)
            .ThenBy(activity => activity.Month)
            .ToList();

        var monthlyActivity = monthlyGroups
            .Select(activity => new MonthlyOrderActivityDto(
                activity.Year,
                activity.Month,
                $"{activity.Year}-{activity.Month:00}",
                activity.OrdersCount,
                activity.TotalAmount))
            .ToList();

        return new DashboardStatisticsDto(
            totalOrders,
            pendingOrders,
            completedOrders,
            cancelledOrders,
            activeCustomers,
            totalAmount,
            dailyActivity,
            monthlyActivity);
    }
}
