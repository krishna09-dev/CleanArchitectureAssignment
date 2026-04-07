using CleanArchitectureAssignment.Application.DTOs.Orders;
using CleanArchitectureAssignment.Application.Interfaces;
using CleanArchitectureAssignment.Domain.Entities;

namespace CleanArchitectureAssignment.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICustomerRepository _customerRepository;

    public OrderService(IOrderRepository orderRepository, ICustomerRepository customerRepository)
    {
        _orderRepository = orderRepository;
        _customerRepository = customerRepository;
    }

    public async Task<IEnumerable<OrderDto>> GetAllAsync()
    {
        var orders = await _orderRepository.GetAllAsync();

        return orders.Select(o => new OrderDto
        {
            Id = o.Id,
            CustomerId = o.CustomerId,
            OrderDate = o.OrderDate,
            TotalAmount = o.TotalAmount,
            Status = o.Status
        });
    }

    public async Task<OrderDto?> GetByIdAsync(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        if (order == null) return null;

        return new OrderDto
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            Status = order.Status
        };
    }

    public async Task<IEnumerable<OrderDto>> GetByCustomerIdAsync(int customerId)
    {
        var orders = await _orderRepository.GetOrdersByCustomerIdAsync(customerId);

        return orders.Select(o => new OrderDto
        {
            Id = o.Id,
            CustomerId = o.CustomerId,
            OrderDate = o.OrderDate,
            TotalAmount = o.TotalAmount,
            Status = o.Status
        });
    }

    public async Task<OrderDto?> CreateAsync(CreateOrderDto dto)
    {
        var customer = await _customerRepository.GetByIdAsync(dto.CustomerId);
        if (customer == null) return null;

        var order = new Order
        {
            CustomerId = dto.CustomerId,
            OrderDate = dto.OrderDate,
            TotalAmount = dto.TotalAmount,
            Status = dto.Status
        };

        await _orderRepository.AddAsync(order);
        await _orderRepository.SaveChangesAsync();

        return new OrderDto
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            Status = order.Status
        };
    }

    public async Task<bool> UpdateAsync(int id, UpdateOrderDto dto)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        if (order == null) return false;

        var customer = await _customerRepository.GetByIdAsync(dto.CustomerId);
        if (customer == null) return false;

        order.CustomerId = dto.CustomerId;
        order.OrderDate = dto.OrderDate;
        order.TotalAmount = dto.TotalAmount;
        order.Status = dto.Status;

        _orderRepository.Update(order);
        await _orderRepository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        if (order == null) return false;

        _orderRepository.Delete(order);
        await _orderRepository.SaveChangesAsync();
        return true;
    }
}