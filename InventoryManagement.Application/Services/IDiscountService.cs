using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Services;

public interface IDiscountService
{
    decimal ApplyBestDiscount(Customer customer, List<(Product product, int qty)> items);
}
