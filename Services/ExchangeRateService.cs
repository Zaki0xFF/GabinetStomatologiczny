using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace GabinetStomatologiczny.Services
{
    public interface IExchangeRateService
    {
        Task<Dictionary<string, decimal>> GetExchangeRatesAsync();
    }

    public class ExchangeRateService : IExchangeRateService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
        private const string CacheKey = "ExchangeRates";

        public ExchangeRateService(HttpClient httpClient, IMemoryCache cache)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public async Task<Dictionary<string, decimal>> GetExchangeRatesAsync()
        {
            if (!_cache.TryGetValue(CacheKey, out Dictionary<string, decimal>? rates) || rates == null)
            {
                rates = new Dictionary<string, decimal>
                {
                    { "EUR", 4.30m },
                    { "USD", 4.00m }
                };

                try
                {
                    var requestEur = new HttpRequestMessage(HttpMethod.Get, "https://api.nbp.pl/api/exchangerates/rates/a/eur/?format=json");
                    requestEur.Headers.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) DentalApp/1.0");

                    var responseEur = await _httpClient.SendAsync(requestEur);
                    if (responseEur.IsSuccessStatusCode)
                    {
                        var data = await responseEur.Content.ReadFromJsonAsync<NbpResponse>();
                        if (data?.Rates != null && data.Rates.Count > 0)
                        {
                            rates["EUR"] = data.Rates[0].Mid;
                        }
                    }

                    var requestUsd = new HttpRequestMessage(HttpMethod.Get, "https://api.nbp.pl/api/exchangerates/rates/a/usd/?format=json");
                    requestUsd.Headers.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) DentalApp/1.0");

                    var responseUsd = await _httpClient.SendAsync(requestUsd);
                    if (responseUsd.IsSuccessStatusCode)
                    {
                        var data = await responseUsd.Content.ReadFromJsonAsync<NbpResponse>();
                        if (data?.Rates != null && data.Rates.Count > 0)
                        {
                            rates["USD"] = data.Rates[0].Mid;
                        }
                    }

                    _cache.Set(CacheKey, rates, TimeSpan.FromHours(1));
                }
                catch
                {
                    // Silent fallback to defaults
                }
            }

            return rates;
        }
    }

    public class NbpResponse
    {
        public string Table { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public List<NbpRate> Rates { get; set; } = new();
    }

    public class NbpRate
    {
        public string No { get; set; } = string.Empty;
        public string EffectiveDate { get; set; } = string.Empty;
        public decimal Mid { get; set; }
    }
}
