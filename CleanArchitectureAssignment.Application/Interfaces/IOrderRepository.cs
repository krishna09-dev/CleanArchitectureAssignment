using CleanArchitectureAssignment.Domain.Entities;

namespace CleanArchitectureAssignment.Application.Interfaces;

public interface IOrderRepository : IRepositoryBase<Order>
{
    Task<IEnumerable<Order>> GetOrdersByCustomerIdAsync(int customerId);
    Task<Order?> GetOrderWithItemsAsync(int id);
}