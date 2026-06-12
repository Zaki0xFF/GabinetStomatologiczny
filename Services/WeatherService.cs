using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace GabinetStomatologiczny.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
        private const string CacheKey = "WarsawWeather";

        public WeatherService(HttpClient httpClient, IMemoryCache cache)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public async Task<WeatherInfo?> GetCurrentWeatherAsync()
        {
            if (!_cache.TryGetValue(CacheKey, out WeatherInfo? weather) || weather == null)
            {
                try
                {
                    var response = await _httpClient.GetFromJsonAsync<OpenMeteoResponse>(
                        "https://api.open-meteo.com/v1/forecast?latitude=52.2297&longitude=21.0122&current_weather=true"
                    );

                    if (response?.CurrentWeather != null)
                    {
                        weather = new WeatherInfo
                        {
                            Temperature = response.CurrentWeather.Temperature,
                            WindSpeed = response.CurrentWeather.WindSpeed,
                            WeatherCode = response.CurrentWeather.WeatherCode,
                            IsSuccess = true
                        };

                        _cache.Set(CacheKey, weather, TimeSpan.FromMinutes(15));
                    }
                }
                catch
                {
                    weather = new WeatherInfo { IsSuccess = false };
                }
            }

            return weather;
        }
    }

    public class OpenMeteoResponse
    {
        [JsonPropertyName("current_weather")]
        public OpenMeteoCurrentWeather? CurrentWeather { get; set; }
    }

    public class OpenMeteoCurrentWeather
    {
        [JsonPropertyName("temperature")]
        public double Temperature { get; set; }

        [JsonPropertyName("windspeed")]
        public double WindSpeed { get; set; }

        [JsonPropertyName("weathercode")]
        public int WeatherCode { get; set; }
    }
}
