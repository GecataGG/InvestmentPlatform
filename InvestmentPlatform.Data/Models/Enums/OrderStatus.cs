namespace InvestmentPlatform.Data.Models.Enums
{
    public enum OrderStatus
    {
        Pending = 1,    // чака изпълнение (Limit)
        Filled = 2,     // изпълнена
        Cancelled = 3,  // отменена от потребителя
        Rejected = 4    // отказана (недостатъчни средства/наличност)
    }
}