using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using HIKToday.Web.Models.ViewModels;
using Microsoft.Extensions.Caching.Memory;

namespace HIKToday.Web.Services;

/// <summary>
/// Fetches and caches hourly Hellerup weather data from the free Open-Meteo API.
/// </summary>
public class HellerupWeatherService : IWeatherService
{
    private const string CacheKey = "hellerup_hourly_weather";
    private const string OpenMeteoUrl =
        "https://api.open-meteo.com/v1/forecast?latitude=55.7311&longitude=12.5676&hourly=temperature_2m,precipitation,wind_speed_10m&timezone=Europe%2FCopenhagen&forecast_days=14";

    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;
    private readonly ILogger<HellerupWeatherService> _logger;

    public HellerupWeatherService(
        HttpClient httpClient,
        IMemoryCache cache,
        ILogger<HellerupWeatherService> logger)
    {
        _httpClient = httpClient;
        _cache = cache;
        _logger = logger;
    }

    public async Task<WeatherPillViewModel?> GetHellerupForecastAsync(
        DateTime startTime,
        CancellationToken cancellationToken = default)
    {
        var hourlyMap = await GetOrFetchForecastMapAsync(cancellationToken);
        if (hourlyMap is null || hourlyMap.Count == 0)
        {
            return null;
        }

        var hourSlot = new DateTime(startTime.Year, startTime.Month, startTime.Day, startTime.Hour, 0, 0);
        return hourlyMap.TryGetValue(hourSlot, out var pill) ? pill : null;
    }

    private async Task<Dictionary<DateTime, WeatherPillViewModel>?> GetOrFetchForecastMapAsync(
        CancellationToken cancellationToken)
    {
        if (_cache.TryGetValue(CacheKey, out Dictionary<DateTime, WeatherPillViewModel>? cached) && cached is not null)
        {
            return cached;
        }

        try
        {
            using var response = await _httpClient.GetAsync(OpenMeteoUrl, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Open-Meteo returned HTTP {StatusCode}", (int)response.StatusCode);
                return null;
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var payload = await JsonSerializer.DeserializeAsync<OpenMeteoResponse>(stream, cancellationToken: cancellationToken);
            if (payload?.Hourly is null)
            {
                return null;
            }

            var map = BuildHourlyMap(payload.Hourly);
            _cache.Set(CacheKey, map, TimeSpan.FromMinutes(30));
            return map;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not fetch live Hellerup weather from Open-Meteo.");
            return null;
        }
    }

    private static Dictionary<DateTime, WeatherPillViewModel> BuildHourlyMap(OpenMeteoHourly hourly)
    {
        var map = new Dictionary<DateTime, WeatherPillViewModel>();
        var count = Math.Min(
            hourly.Time.Count,
            Math.Min(hourly.Temperature2m.Count, Math.Min(hourly.Precipitation.Count, hourly.WindSpeed10m.Count)));

        for (var i = 0; i < count; i++)
        {
            if (!DateTime.TryParseExact(
                    hourly.Time[i],
                    "yyyy-MM-dd'T'HH:mm",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var slot))
            {
                continue;
            }

            var tempC = (int)Math.Round(hourly.Temperature2m[i]);
            var precip = hourly.Precipitation[i];
            var windKmh = hourly.WindSpeed10m[i];

            var windLabel = GetWindLabel(windKmh);
            var rainLabel = GetRainLabel(precip);
            var isDry = rainLabel == "Dry";

            map[slot] = new WeatherPillViewModel
            {
                TemperatureC = tempC,
                WindLabel = windLabel,
                RainLabel = rainLabel,
                IconType = isDry ? "wind" : "rain",
                Summary = isDry
                    ? $"{tempC}°C · {windLabel} · Dry"
                    : $"{tempC}°C · {rainLabel}"
            };
        }

        return map;
    }

    private static string GetWindLabel(double windKmh) => windKmh switch
    {
        < 8 => "Calm",
        < 22 => "Light wind",
        < 38 => "Breezy",
        _ => "Windy"
    };

    private static string GetRainLabel(double precipitationMm) => precipitationMm switch
    {
        < 0.1 => "Dry",
        < 1.5 => "Light rain",
        _ => "Rain"
    };

    private sealed class OpenMeteoResponse
    {
        [JsonPropertyName("hourly")]
        public OpenMeteoHourly? Hourly { get; set; }
    }

    private sealed class OpenMeteoHourly
    {
        [JsonPropertyName("time")]
        public List<string> Time { get; set; } = [];

        [JsonPropertyName("temperature_2m")]
        public List<double> Temperature2m { get; set; } = [];

        [JsonPropertyName("precipitation")]
        public List<double> Precipitation { get; set; } = [];

        [JsonPropertyName("wind_speed_10m")]
        public List<double> WindSpeed10m { get; set; } = [];
    }
}
