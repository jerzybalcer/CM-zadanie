using MediatR;
using InventoryManagement.Application.Models;

namespace InventoryManagement.Application.Commands;

public class CreateOrderCommand : IRequest<Guid>
{
    public Guid CustomerId { get; set; }

    public List<CreateOrderItemDto> Products { get; set; } = new();
}