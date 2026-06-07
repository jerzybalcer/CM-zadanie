using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Repositories;

namespace InventoryManagement.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly InventoryDbContext _context;

    public OrderRepository(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task Add(Order order, CancellationToken ct)
    {
        await _context.Orders.AddAsync(order, ct);
        await _context.SaveChangesAsync(ct);
    }
}