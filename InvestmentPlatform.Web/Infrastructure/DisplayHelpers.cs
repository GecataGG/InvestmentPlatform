using InvestmentPlatform.Data.Models.Enums;

namespace InvestmentPlatform.Web.Infrastructure
{
    public static class DisplayHelpers
    {
        public static string ChangeClass(decimal value)
            => value > 0 ? "text-success" : value < 0 ? "text-danger" : "text-muted";

        public static string Percent(decimal value)
            => $"{(value > 0 ? "+" : "")}{value:N2}%";

        public static string Money(decimal value)
            => $"{(value < 0 ? "-" : "")}${Math.Abs(value):N2}";

        public static string SignedMoney(decimal value)
            => $"{(value > 0 ? "+" : value < 0 ? "-" : "")}${Math.Abs(value):N2}";

        public static string Quantity(decimal value)
            => value.ToString("0.####");

        public static string AssetTypeText(AssetType type)
            => type == AssetType.ETF ? "ETF" : "Акция";

        public static string OrderSideText(OrderSide side)
            => side == OrderSide.Buy ? "Покупка" : "Продажба";

        public static string OrderTypeText(OrderType type)
            => type == OrderType.Market ? "Пазарна" : "Лимитирана";

        public static string OrderStatusText(OrderStatus status) => status switch
        {
            OrderStatus.Pending => "Чакаща",
            OrderStatus.Filled => "Изпълнена",
            OrderStatus.Cancelled => "Отменена",
            OrderStatus.Rejected => "Отказана",
            _ => status.ToString()
        };

        public static string OrderStatusBadge(OrderStatus status) => status switch
        {
            OrderStatus.Pending => "bg-warning text-dark",
            OrderStatus.Filled => "bg-success",
            OrderStatus.Cancelled => "bg-secondary",
            OrderStatus.Rejected => "bg-danger",
            _ => "bg-light text-dark"
        };
    }
}