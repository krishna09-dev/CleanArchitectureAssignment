using CleanArchitectureAssignment.Application.Interfaces;
using CleanArchitectureAssignment.Domain.Entities;
using CleanArchitectureAssignment.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitectureAssignment.Infrastructure.Repositories;

public class OrderRepository : RepositoryBase<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Order>> GetOrdersByCustomerIdAsync(int customerId)
    {
        return await Context.Orders
            .Where(o => o.CustomerId == customerId)
            .ToListAsync();
    }

    public async Task<Order?> GetOrderWithItemsAsync(int id)
    {
        return await Context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id);
    }
}