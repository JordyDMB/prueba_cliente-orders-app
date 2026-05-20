using ClienteOrders.Application.Auth.Commands.Login;
using ClienteOrders.Application.Auth.Commands.Register;
using ClienteOrders.Application.Customers.Commands.Create;
using ClienteOrders.Application.Customers.Commands.Delete;
using ClienteOrders.Application.Customers.Commands.Update;
using ClienteOrders.Application.Customers.Queries.GetAll;
using ClienteOrders.Application.Customers.Queries.GetById;
using ClienteOrders.Application.Dashboard.Queries.GetStatistics;
using ClienteOrders.Application.Orders.Commands.Cancel;
using ClienteOrders.Application.Orders.Commands.Complete;
using ClienteOrders.Application.Orders.Commands.Create;
using ClienteOrders.Application.Orders.Commands.Delete;
using ClienteOrders.Application.Orders.Commands.Update;
using ClienteOrders.Application.Orders.Queries.GetAll;
using ClienteOrders.Application.Orders.Queries.GetById;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace ClienteOrders.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<IRegisterCommandHandler, RegisterCommandHandler>();
        services.AddScoped<ILoginCommandHandler, LoginCommandHandler>();

        services.AddScoped<ICreateCustomerCommandHandler, CreateCustomerCommandHandler>();
        services.AddScoped<IUpdateCustomerCommandHandler, UpdateCustomerCommandHandler>();
        services.AddScoped<IDeleteCustomerCommandHandler, DeleteCustomerCommandHandler>();
        services.AddScoped<IGetAllCustomersQueryHandler, GetAllCustomersQueryHandler>();
        services.AddScoped<IGetCustomerByIdQueryHandler, GetCustomerByIdQueryHandler>();

        services.AddScoped<ICreateOrderCommandHandler, CreateOrderCommandHandler>();
        services.AddScoped<IUpdateOrderCommandHandler, UpdateOrderCommandHandler>();
        services.AddScoped<IDeleteOrderCommandHandler, DeleteOrderCommandHandler>();
        services.AddScoped<ICompleteOrderCommandHandler, CompleteOrderCommandHandler>();
        services.AddScoped<ICancelOrderCommandHandler, CancelOrderCommandHandler>();
        services.AddScoped<IGetAllOrdersQueryHandler, GetAllOrdersQueryHandler>();
        services.AddScoped<IGetOrderByIdQueryHandler, GetOrderByIdQueryHandler>();

        services.AddScoped<IGetDashboardStatisticsQueryHandler, GetDashboardStatisticsQueryHandler>();

        return services;
    }
}
