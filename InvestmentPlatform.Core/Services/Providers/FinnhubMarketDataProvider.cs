using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace InvestmentPlatform.Core.Services.Providers
{
    public class FinnhubMarketDataProvider : IMarketDataProvider
    {
        private readonly HttpClient httpClient;
        private readonly ILogger<FinnhubMarketDataProvider> logger;

        public FinnhubMarketDataProvider(HttpClient httpClient, ILogger<FinnhubMarketDataProvider> logger)
        {
            this.httpClient = httpClient;
            this.logger = logger;
        }

        public string Name => "Finnhub";

        public async Task<PriceQuoteDto?> GetQuoteAsync(string symbol, decimal lastKnownPrice, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await httpClient.GetFromJsonAsync<FinnhubQuoteResponse>(
                    $"quote?symbol={Uri.EscapeDataString(symbol)}", cancellationToken);

                // Finnhub връща 0, когато символът не е намерен
                if (response == null || response.Current <= 0)
                {
                    return null;
                }

                return new PriceQuoteDto
                {
                    Symbol = symbol,
                    Price = response.Current,
                    PreviousClose = response.PreviousClose,
                    Open = response.Open,
                    High = response.High,
                    Low = response.Low,
                    Timestamp = response.Timestamp > 0
                        ? DateTimeOffset.FromUnixTimeSeconds(response.Timestamp).UtcDateTime
                        : DateTime.UtcNow
                };
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                // При недостъпен API не спираме приложението – просто пропускаме този символ
                logger.LogWarning(ex, "Неуспешно извличане на цена за {Symbol} от Finnhub", symbol);
                return null;
            }
        }

        // Форматът на отговора на Finnhub /quote
        private sealed class FinnhubQuoteResponse
        {
            [JsonPropertyName("c")] public decimal Current { get; set; }
            [JsonPropertyName("pc")] public decimal PreviousClose { get; set; }
            [JsonPropertyName("o")] public decimal Open { get; set; }
            [JsonPropertyName("h")] public decimal High { get; set; }
            [JsonPropertyName("l")] public decimal Low { get; set; }
            [JsonPropertyName("t")] public long Timestamp { get; set; }
        }
    }
}