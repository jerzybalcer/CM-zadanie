using MediatR;
using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Application.Products.Commands;

public class CreateProductCommand : IRequest<Guid>
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string Description { get; set; } = null!;

    [Required]
    public decimal Price { get; set; }

    [Required]
    public int Stock { get; set; }
}