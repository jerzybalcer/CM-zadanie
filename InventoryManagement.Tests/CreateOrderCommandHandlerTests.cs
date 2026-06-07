using FluentAssertions;
using InventoryManagement.Application.Commands;
using InventoryManagement.Application.Handlers;
using InventoryManagement.Application.Services;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Repositories;
using Moq;

public class CreateOrderCommandHandlerTests
{
    [Fact]
    public async Task should_throw_when_stock_is_insufficient()
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Item",
            Price = 100,
            Stock = 1
        };

        var productRepo = new Mock<IProductRepository>();

        productRepo.Setup(x => x.GetById(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var handler = new CreateOrderCommandHandler(
            productRepo.Object,
            Mock.Of<IOrderRepository>(),
            Mock.Of<ICustomerRepository>(),
            Mock.Of<IDiscountService>());

        var command = new CreateOrderCommand
        {
            CustomerId = Guid.NewGuid(),
            Products = new()
            {
                new() { ProductId = product.Id, Quantity = 10 }
            }
        };

        Func<Task> act = async () =>
            await handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<Exception>();
    }

    [Fact]
    public async Task should_reduce_stock()
    {
        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            Location = "US"
        };

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Item",
            Price = 100,
            Stock = 10
        };

        var productRepo = new Mock<IProductRepository>();

        productRepo.Setup(x => x.GetById(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        productRepo.Setup(x => x.Update(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var customerRepo = new Mock<ICustomerRepository>();

        customerRepo.Setup(x => x.GetById(customer.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        var handler = new CreateOrderCommandHandler(
            productRepo.Object,
            Mock.Of<IOrderRepository>(),
            customerRepo.Object,
            Mock.Of<IDiscountService>());

        var command = new CreateOrderCommand
        {
            CustomerId = customer.Id,
            Products = new()
        {
            new() { ProductId = product.Id, Quantity = 3 }
        }
        };

        await handler.Handle(command, CancellationToken.None);

        product.Stock.Should().Be(7);
    }
}