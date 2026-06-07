using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Domain.Repositories;

public interface IOrderRepository
{
    Task Add(Order order, CancellationToken ct);
}