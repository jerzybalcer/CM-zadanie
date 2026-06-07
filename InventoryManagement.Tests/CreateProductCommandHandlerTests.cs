using FluentAssertions;
using Moq;
using InventoryManagement.Application.Products.Commands;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Repositories;

public class CreateProductCommandHandlerTests
{
    [Fact]
    public async Task should_create_product()
    {
        var repo = new Mock<IProductRepository>();

        repo.Setup(x => x.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = new CreateProductCommandHandler(repo.Object);

        var command = new CreateProductCommand
        {
            Name = "Test",
            Description = "Desc",
            Price = 10,
            Stock = 5
        };

        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().NotBeEmpty();
        repo.Verify(x => x.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}