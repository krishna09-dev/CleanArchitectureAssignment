using CleanArchitectureAssignment.Application.Interfaces;
using CleanArchitectureAssignment.Domain.Entities;
using CleanArchitectureAssignment.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitectureAssignment.Infrastructure.Repositories;

public class OrderItemRepository : RepositoryBase<OrderItem>, IOrderItemRepository
{
    public OrderItemRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<OrderItem>> GetItemsByOrderIdAsync(int orderId)
    {
        return await Context.OrderItems
            .Where(i => i.OrderId == orderId)
            .ToListAsync();
    }
}