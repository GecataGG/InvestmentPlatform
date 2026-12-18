using InvestmentPlatform.Core.Common;
using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Data.Models;
using InvestmentPlatform.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvestmentPlatform.Core.Services
{
    public class WatchlistService : IWatchlistService
    {
        private const string DefaultWatchlistName = "Моят списък";

        private readonly IWatchlistRepository watchlistRepository;
        private readonly IAssetRepository assetRepository;
        private readonly IUnitOfWork unitOfWork;

        public WatchlistService(
            IWatchlistRepository watchlistRepository,
            IAssetRepository assetRepository,
            IUnitOfWork unitOfWork)
        {
            this.watchlistRepository = watchlistRepository;
            this.assetRepository = assetRepository;
            this.unitOfWork = unitOfWork;
        }

        public async Task<WatchlistDto> GetUserWatchlistAsync(string userId)
        {
            await GetOrCreateDefaultAsync(userId);

            var watchlist = (await watchlistRepository.GetUserWatchlistsAsync(userId)).First();

            return new WatchlistDto
            {
                Id = watchlist.Id,
                Name = watchlist.Name,
                Items = watchlist.Items
                    .OrderBy(i => i.Asset.Symbol)
                    .Select(i => new WatchlistItemDto
                    {
                        AssetId = i.AssetId,
                        Symbol = i.Asset.Symbol,
                        Name = i.Asset.Name,
                        AssetType = i.Asset.AssetType,
                        CurrentPrice = i.Asset.CurrentPrice,
                        ChangePercent = i.Asset.PreviousClose == 0
                            ? 0
                            : Math.Round((i.Asset.CurrentPrice - i.Asset.PreviousClose) / i.Asset.PreviousClose * 100, 2),
                        AddedAt = i.AddedAt
                    })
                    .ToList()
            };
        }

        public async Task<ServiceResult> AddAssetAsync(string userId, int assetId)
        {
            var asset = await assetRepository.GetByIdAsync(assetId);

            if (asset == null || !asset.IsActive)
            {
                return ServiceResult.Fail("Активът не е намерен.");
            }

            var watchlist = await GetOrCreateDefaultAsync(userId);

            if (watchlist.Items.Any(i => i.AssetId == assetId))
            {
                return ServiceResult.Ok();
            }

            await watchlistRepository.AddItemAsync(new WatchlistItem
            {
                WatchlistId = watchlist.Id,
                AssetId = assetId
            });

            try
            {
                await unitOfWork.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Добавен е междувременно от друга заявка (уникален индекс) – резултатът е същият
            }

            return ServiceResult.Ok();
        }

        public async Task<ServiceResult> RemoveAssetAsync(string userId, int assetId)
        {
            var watchlist = await watchlistRepository.GetFirstForUserAsync(userId);

            if (watchlist == null)
            {
                return ServiceResult.Fail("Активът не е в списъка за наблюдение.");
            }

            var item = await watchlistRepository.GetItemAsync(watchlist.Id, assetId);

            if (item == null)
            {
                return ServiceResult.Fail("Активът не е в списъка за наблюдение.");
            }

            watchlistRepository.RemoveItem(item);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Ok();
        }

        public async Task<ServiceResult<bool>> ToggleAsync(string userId, int assetId)
        {
            if (await IsInWatchlistAsync(userId, assetId))
            {
                var removed = await RemoveAssetAsync(userId, assetId);
                return removed.Success
                    ? ServiceResult<bool>.Ok(false)
                    : ServiceResult<bool>.Fail(removed.ErrorMessage!);
            }

            var added = await AddAssetAsync(userId, assetId);
            return added.Success
                ? ServiceResult<bool>.Ok(true)
                : ServiceResult<bool>.Fail(added.ErrorMessage!);
        }

        public async Task<bool> IsInWatchlistAsync(string userId, int assetId)
            => await watchlistRepository.IsAssetInUserWatchlistsAsync(userId, assetId);

        private async Task<Watchlist> GetOrCreateDefaultAsync(string userId)
        {
            var watchlist = await watchlistRepository.GetFirstForUserAsync(userId);

            if (watchlist != null)
            {
                return watchlist;
            }

            watchlist = new Watchlist
            {
                UserId = userId,
                Name = DefaultWatchlistName
            };

            await watchlistRepository.AddAsync(watchlist);
            await unitOfWork.SaveChangesAsync();

            return watchlist;
        }
    }
}