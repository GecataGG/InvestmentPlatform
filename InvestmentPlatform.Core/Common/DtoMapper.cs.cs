using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Data.Models;

namespace InvestmentPlatform.Core.Common
{
    // Превръщане на Entity обекти в DTO-та на едно място
    public static class DtoMapper
    {
        public static AssetDto ToDto(this Asset asset) => new()
        {
            Id = asset.Id,
            Symbol = asset.Symbol,
            Name = asset.Name,
            Description = asset.Description,
            AssetType = asset.AssetType,
            Exchange = asset.Exchange,
            Sector = asset.Sector,
            Currency = asset.Currency,
            CurrentPrice = asset.CurrentPrice,
            PreviousClose = asset.PreviousClose,
            PriceUpdatedAt = asset.PriceUpdatedAt
        };

        public static AssetSearchResultDto ToSearchResultDto(this Asset asset) => new()
        {
            Id = asset.Id,
            Symbol = asset.Symbol,
            Name = asset.Name,
            AssetType = asset.AssetType,
            CurrentPrice = asset.CurrentPrice,
            ChangePercent = asset.PreviousClose == 0
                ? 0
                : Math.Round((asset.CurrentPrice - asset.PreviousClose) / asset.PreviousClose * 100, 2)
        };

        // Пълното име на типа, за да няма объркване с namespace-и със същото име
        public static DailyCandleDto ToDto(this InvestmentPlatform.Data.Models.PriceHistory candle) => new()
        {
            Date = candle.Date,
            Open = candle.Open,
            High = candle.High,
            Low = candle.Low,
            Close = candle.Close,
            Volume = candle.Volume
        };

        public static OrderDto ToDto(this Order order) => new()
        {
            Id = order.Id,
            AssetId = order.AssetId,
            Symbol = order.Asset?.Symbol ?? string.Empty,
            AssetName = order.Asset?.Name ?? string.Empty,
            OrderType = order.OrderType,
            OrderSide = order.OrderSide,
            Quantity = order.Quantity,
            LimitPrice = order.LimitPrice,
            ExecutedPrice = order.ExecutedPrice,
            Status = order.Status,
            RejectionReason = order.RejectionReason,
            CreatedAt = order.CreatedAt,
            ExecutedAt = order.ExecutedAt,
            CancelledAt = order.CancelledAt
        };

        public static TransactionDto ToDto(this Transaction transaction) => new()
        {
            Id = transaction.Id,
            Symbol = transaction.Asset?.Symbol ?? string.Empty,
            AssetName = transaction.Asset?.Name ?? string.Empty,
            TransactionType = transaction.TransactionType,
            Quantity = transaction.Quantity,
            Price = transaction.Price,
            TotalAmount = transaction.TotalAmount,
            RealizedProfitLoss = transaction.RealizedProfitLoss,
            CreatedAt = transaction.CreatedAt
        };

        public static HoldingDto ToDto(this PortfolioHolding holding) => new()
        {
            AssetId = holding.AssetId,
            Symbol = holding.Asset?.Symbol ?? string.Empty,
            Name = holding.Asset?.Name ?? string.Empty,
            AssetType = holding.Asset?.AssetType ?? default,
            Quantity = holding.Quantity,
            AveragePurchasePrice = holding.AveragePurchasePrice,
            CurrentPrice = holding.Asset?.CurrentPrice ?? 0,
            PreviousClose = holding.Asset?.PreviousClose ?? 0
        };
    }
}