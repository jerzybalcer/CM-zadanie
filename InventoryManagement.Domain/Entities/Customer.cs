namespace InventoryManagement.Domain.Entities;

public class Customer
{
    public Guid Id { get; set; }

    public string Location { get; set; } = null!;
}