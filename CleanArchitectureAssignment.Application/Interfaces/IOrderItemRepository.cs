using CleanArchitectureAssignment.Domain.Entities;

namespace CleanArchitectureAssignment.Application.Interfaces;

public interface IOrderItemRepository : IRepositoryBase<OrderItem>
{
    Task<IEnumerable<OrderItem>> GetItemsByOrderIdAsync(int orderId);
}