using InventoryManagement.Application.Common;

public class FakeDateTimeProvider : IDateTimeProvider
{
    public DateTime Now { get; }

    public FakeDateTimeProvider(DateTime fixedDate)
    {
        Now = fixedDate;
    }
}