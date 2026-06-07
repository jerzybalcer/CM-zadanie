using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly InventoryDbContext _context;

    public CustomerRepository(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<Customer?> GetById(Guid id, CancellationToken ct)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }
}