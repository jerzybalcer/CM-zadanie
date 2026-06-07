using InventoryManagement.Application.Models;
using MediatR;

namespace InventoryManagement.Application.Products.Queries;

public record GetProductsQuery : IRequest<List<ProductDto>>;