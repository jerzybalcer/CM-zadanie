using MediatR;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Repositories;
using InventoryManagement.Application.Commands;
using InventoryManagement.Application.Services;

namespace InventoryManagement.Application.Handlers;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IProductRepository _productRepo;
    private readonly IOrderRepository _orderRepo;
    private readonly ICustomerRepository _customerRepo;
    private readonly IDiscountService _discountService;

    public CreateOrderCommandHandler(
        IProductRepository productRepo,
        IOrderRepository orderRepo,
        ICustomerRepository customerRepo,
        IDiscountService discountService)
    {
        _productRepo = productRepo;
        _orderRepo = orderRepo;
        _customerRepo = customerRepo;
        _discountService = discountService;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        var customer = await _customerRepo.GetById(request.CustomerId, ct);
        if (customer == null) throw new Exception("Customer not found");

        var products = new List<(Product product, int qty)>();

        foreach (var item in request.Products)
        {
            var product = await _productRepo.GetById(item.ProductId, ct);

            if (product == null)
                throw new Exception("Product not found");

            if (product.Stock < item.Quantity)
                throw new Exception($"Not enough stock for {product.Name}");

            product.Stock -= item.Quantity;
            await _productRepo.Update(product, ct);

            products.Add((product, item.Quantity));
        }

        var total = _discountService.ApplyBestDiscount(customer, products);

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = request.CustomerId,
            TotalPrice = total,
            CreatedAt = DateTime.UtcNow,
            Items = products.Select(x => new OrderItem
            {
                ProductId = x.product.Id,
                Quantity = x.qty,
                UnitPrice = x.product.Price
            }).ToList()
        };

        await _orderRepo.Add(order, ct);

        return order.Id;
    }
}