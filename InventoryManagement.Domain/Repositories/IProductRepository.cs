using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Domain.Repositories;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync(CancellationToken cancellationToken);

    Task<Product?> GetById(Guid id, CancellationToken cancellationToken);

    Task AddAsync(Product product, CancellationToken cancellationToken);

    Task Update(Product product, CancellationToken cancellationToken);
}