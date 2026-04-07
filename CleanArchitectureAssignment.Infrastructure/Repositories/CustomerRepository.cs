using CleanArchitectureAssignment.Application.Interfaces;
using CleanArchitectureAssignment.Domain.Entities;
using CleanArchitectureAssignment.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitectureAssignment.Infrastructure.Repositories;

public class CustomerRepository : RepositoryBase<Customer>, ICustomerRepository
{
    public CustomerRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Customer?> GetCustomerWithOrdersAsync(int id)
    {
        return await Context.Customers
            .Include(c => c.Orders)
            .FirstOrDefaultAsync(c => c.Id == id);
    }
}