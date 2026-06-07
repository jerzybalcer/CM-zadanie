using InventoryManagement.Domain.Entities;
using InventoryManagement.Application.Common;

namespace InventoryManagement.Application.Services;

public class DiscountService : IDiscountService
{
    private readonly IDateTimeProvider _time;

    public DiscountService(IDateTimeProvider time)
    {
        _time = time;
    }

    public decimal ApplyBestDiscount(Customer customer, List<(Product product, int qty)> items)
    {
        var totalUnits = items.Sum(x => x.qty);
        var basePrice = items.Sum(x => x.product.Price * x.qty);

        decimal volumeDiscount =
            totalUnits >= 50 ? 0.30m :
            totalUnits >= 10 ? 0.20m :
            totalUnits >= 5 ? 0.10m : 0m;

        decimal seasonalDiscount = GetSeasonalDiscount(items);

        decimal locationModifier = customer.Location switch
        {
            "EU" => 1.15m,
            "ASIA" => 1.05m,
            _ => 1.00m
        };

        var priceWithLocation = basePrice * locationModifier;

        var volumePrice = priceWithLocation * (1 - volumeDiscount);
        var seasonalPrice = priceWithLocation * (1 - seasonalDiscount);

        return Math.Min(priceWithLocation, Math.Min(volumePrice, seasonalPrice));
    }

    private decimal GetSeasonalDiscount(List<(Product product, int qty)> items)
    {
        var now = _time.Now;

        // Black Friday (przykład: listopad)
        if (now.Month == 11)
            return 0.25m;

        // Holiday - 15% na najdroższy produkt
        if (now.Month == 12)
        {
            var mostExpensive = items.MaxBy(x => x.product.Price);
            if (mostExpensive.product != null)
                return 0.15m;
        }

        return 0m;
    }
}