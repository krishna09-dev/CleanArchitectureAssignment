using CleanArchitectureAssignment.Domain.Entities;

namespace CleanArchitectureAssignment.Application.Interfaces;

public interface ICustomerRepository : IRepositoryBase<Customer>
{
    Task<Customer?> GetCustomerWithOrdersAsync(int id);
}