using CleanArchitectureAssignment.Application.Interfaces;
using CleanArchitectureAssignment.Application.Services;
using CleanArchitectureAssignment.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitectureAssignment.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderItemRepository, OrderItemRepository>();

        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IOrderItemService, OrderItemService>();

        return services;
    }
}