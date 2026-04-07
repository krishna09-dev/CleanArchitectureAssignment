using CleanArchitectureAssignment.Application.DTOs.OrderItems;
using CleanArchitectureAssignment.Application.Interfaces;
using CleanArchitectureAssignment.Domain.Entities;

namespace CleanArchitectureAssignment.Application.Services;

public class OrderItemService : IOrderItemService
{
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly IOrderRepository _orderRepository;

    public OrderItemService(IOrderItemRepository orderItemRepository, IOrderRepository orderRepository)
    {
        _orderItemRepository = orderItemRepository;
        _orderRepository = orderRepository;
    }

    public async Task<IEnumerable<OrderItemDto>> GetAllAsync()
    {
        var items = await _orderItemRepository.GetAllAsync();

        return items.Select(i => new OrderItemDto
        {
            Id = i.Id,
            OrderId = i.OrderId,
            ProductName = i.ProductName,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice
        });
    }

    public async Task<OrderItemDto?> GetByIdAsync(int id)
    {
        var item = await _orderItemRepository.GetByIdAsync(id);
        if (item == null) return null;

        return new OrderItemDto
        {
            Id = item.Id,
            OrderId = item.OrderId,
            ProductName = item.ProductName,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice
        };
    }

    public async Task<IEnumerable<OrderItemDto>> GetByOrderIdAsync(int orderId)
    {
        var items = await _orderItemRepository.GetItemsByOrderIdAsync(orderId);

        return items.Select(i => new OrderItemDto
        {
            Id = i.Id,
            OrderId = i.OrderId,
            ProductName = i.ProductName,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice
        });
    }

    public async Task<OrderItemDto?> CreateAsync(CreateOrderItemDto dto)
    {
        var order = await _orderRepository.GetByIdAsync(dto.OrderId);
        if (order == null) return null;

        var item = new OrderItem
        {
            OrderId = dto.OrderId,
            ProductName = dto.ProductName,
            Quantity = dto.Quantity,
            UnitPrice = dto.UnitPrice
        };

        await _orderItemRepository.AddAsync(item);
        await _orderItemRepository.SaveChangesAsync();

        return new OrderItemDto
        {
            Id = item.Id,
            OrderId = item.OrderId,
            ProductName = item.ProductName,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice
        };
    }

    public async Task<bool> UpdateAsync(int id, UpdateOrderItemDto dto)
    {
        var item = await _orderItemRepository.GetByIdAsync(id);
        if (item == null) return false;

        var order = await _orderRepository.GetByIdAsync(dto.OrderId);
        if (order == null) return false;

        item.OrderId = dto.OrderId;
        item.ProductName = dto.ProductName;
        item.Quantity = dto.Quantity;
        item.UnitPrice = dto.UnitPrice;

        _orderItemRepository.Update(item);
        await _orderItemRepository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await _orderItemRepository.GetByIdAsync(id);
        if (item == null) return false;

        _orderItemRepository.Delete(item);
        await _orderItemRepository.SaveChangesAsync();
        return true;
    }
}