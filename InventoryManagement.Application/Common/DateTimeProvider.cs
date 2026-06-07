using InventoryManagement.Application.Common;

namespace InventoryManagement.Infrastructure.Time;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTime Now => DateTime.UtcNow;
}