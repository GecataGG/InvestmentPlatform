using InvestmentPlatform.Core.Common;
using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Models.Enums;
using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace InvestmentPlatform.Core.Services
{
    public class PriceAlertService : IPriceAlertService
    {
        private const int MaxActiveAlertsPerUser = 20;

        private readonly IPriceAlertRepository priceAlertRepository;
        private readonly IAssetRepository assetRepository;
        private readonly IUnitOfWork unitOfWork;
        private readonly ILogger<PriceAlertService> logger;

        public PriceAlertService(
            IPriceAlertRepository priceAlertRepository,
            IAssetRepository assetRepository,
            IUnitOfWork unitOfWork,
            ILogger<PriceAlertService> logger)
        {
            this.priceAlertRepository = priceAlertRepository;
            this.assetRepository = assetRepository;
            this.unitOfWork = unitOfWork;
            this.logger = logger;
        }

        // Above: цената стане >= целевата; Below: цената стане <= целевата
        public static bool ShouldTrigger(AlertCondition condition, decimal targetPrice, decimal currentPrice)
        {
            if (currentPrice <= 0)
            {
                return false;
            }

            return condition == AlertCondition.Above
                ? currentPrice >= targetPrice
                : currentPrice <= targetPrice;
        }

        public async Task<ServiceResult<int>> CreateAsync(string userId, CreatePriceAlertDto dto)
        {
            if (dto.TargetPrice <= 0)
            {
                return ServiceResult<int>.Fail("Целевата цена трябва да е по-голяма от 0.");
            }

            var asset = await assetRepository.GetByIdAsync(dto.AssetId);

            if (asset == null || !asset.IsActive)
            {
                return ServiceResult<int>.Fail("Активът не е намерен.");
            }

            var activeCount = await priceAlertRepository.AllAsNoTracking()
                .CountAsync(a => a.UserId == userId && !a.IsTriggered);

            if (activeCount >= MaxActiveAlertsPerUser)
            {
                return ServiceResult<int>.Fail($"Можете да имате най-много {MaxActiveAlertsPerUser} активни известия.");
            }

            var alert = new PriceAlert
            {
                UserId = userId,
                AssetId = asset.Id,
                TargetPrice = dto.TargetPrice,
                Condition = dto.Condition
            };

            await priceAlertRepository.AddAsync(alert);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult<int>.Ok(alert.Id);
        }

        public async Task<ServiceResult> DeleteAsync(string userId, int alertId)
        {
            // Само известия на този потребител
            var alert = await priceAlertRepository.GetByIdForUserAsync(alertId, userId);

            if (alert == null)
            {
                return ServiceResult.Fail("Известието не е намерено.");
            }

            priceAlertRepository.Delete(alert);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Ok();
        }

        public async Task<IEnumerable<PriceAlertDto>> GetUserAlertsAsync(string userId)
        {
            var alerts = await priceAlertRepository.GetUserAlertsAsync(userId);

            return alerts.Select(a => new PriceAlertDto
            {
                Id = a.Id,
                AssetId = a.AssetId,
                Symbol = a.Asset.Symbol,
                AssetName = a.Asset.Name,
                CurrentPrice = a.Asset.CurrentPrice,
                TargetPrice = a.TargetPrice,
                Condition = a.Condition,
                IsTriggered = a.IsTriggered,
                CreatedAt = a.CreatedAt,
                TriggeredAt = a.TriggeredAt
            }).ToList();
        }

        public async Task<int> CheckAlertsAsync()
        {
            var alerts = await priceAlertRepository.GetActiveAlertsAsync();
            var triggered = 0;

            foreach (var alert in alerts)
            {
                if (ShouldTrigger(alert.Condition, alert.TargetPrice, alert.Asset.CurrentPrice))
                {
                    alert.IsTriggered = true;
                    alert.TriggeredAt = DateTime.UtcNow;
                    triggered++;
                }
            }

            if (triggered > 0)
            {
                await unitOfWork.SaveChangesAsync();
                logger.LogInformation("Задействани ценови известия: {Count}", triggered);
            }

            return triggered;
        }
    }
}