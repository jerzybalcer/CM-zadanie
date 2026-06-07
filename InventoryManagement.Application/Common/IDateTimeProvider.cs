namespace InventoryManagement.Application.Common;

public interface IDateTimeProvider
{
    DateTime Now { get; }
}