using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Domain.Repositories;

public interface ICustomerRepository
{
    Task<Customer?> GetById(Guid id, CancellationToken ct);
}