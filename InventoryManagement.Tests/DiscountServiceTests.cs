using FluentAssertions;
using InventoryManagement.Application.Services;
using InventoryManagement.Domain.Entities;

public class DiscountServiceTests
{
    [Fact]
    public void should_apply_volume_discount()
    {
        var service = new DiscountService(new FakeDateTimeProvider(new DateTime(2024, 03, 01)));

        var customer = new Customer { Location = "US" };

        var items = new List<(Product, int)>
        {
            (new Product { Price = 100 }, 5)
        };

        var result = service.ApplyBestDiscount(customer, items);

        result.Should().Be(450);
    }

    [Fact]
    public void should_apply_location_modifier()
    {
        var service = new DiscountService(new FakeDateTimeProvider(new DateTime(2024, 03, 01)));

        var customer = new Customer { Location = "EU" };

        var items = new List<(Product, int)>
        {
            (new Product { Price = 100 }, 1)
        };

        var result = service.ApplyBestDiscount(customer, items);

        result.Should().Be(115);
    }

    [Fact]
    public void should_apply_black_friday_discount()
    {
        var service = new DiscountService(
            new FakeDateTimeProvider(new DateTime(2024, 11, 29)));

        var customer = new Customer { Location = "US" };

        var items = new List<(Product, int)>
        {
            (new Product { Price = 100 }, 1)
        };

        var result = service.ApplyBestDiscount(customer, items);

        result.Should().Be(75); // 25% discount
    }

    [Fact]
    public void should_use_normal_price_outside_season()
    {
        var service = new DiscountService(
            new FakeDateTimeProvider(new DateTime(2024, 10, 1)));

        var customer = new Customer { Location = "US" };

        var items = new List<(Product, int)>
        {
            (new Product { Price = 100 }, 1)
        };

        var result = service.ApplyBestDiscount(customer, items);

        result.Should().Be(100);
    }
}