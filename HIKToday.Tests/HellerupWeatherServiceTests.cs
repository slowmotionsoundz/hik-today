using System.Net;
using System.Text;
using HIKToday.Web.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;

namespace HIKToday.Tests;

public class HellerupWeatherServiceTests
{
    private const string SampleOpenMeteoJson = """
    {
      "hourly": {
        "time": [
          "2026-11-26T17:00",
          "2026-11-28T10:00"
        ],
        "temperature_2m": [4.2, 6.1],
        "precipitation": [0.0, 0.5],
        "wind_speed_10m": [14.5, 11.0]
      }
    }
    """;

    [Fact]
    public async Task GetHellerupForecastAsync_ParsesDryWindySlot()
    {
        var handler = new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(SampleOpenMeteoJson, Encoding.UTF8, "application/json")
            });

        using var httpClient = new HttpClient(handler);
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var service = new HellerupWeatherService(httpClient, cache, NullLogger<HellerupWeatherService>.Instance);

        var pill = await service.GetHellerupForecastAsync(new DateTime(2026, 11, 26, 17, 15, 0));

        Assert.NotNull(pill);
        Assert.Equal(4, pill.TemperatureC);
        Assert.Equal("Light wind", pill.WindLabel);
        Assert.Equal("Dry", pill.RainLabel);
        Assert.Equal("wind", pill.IconType);
        Assert.Equal("4°C · Light wind · Dry", pill.Summary);
    }

    [Fact]
    public async Task GetHellerupForecastAsync_ParsesLightRainSlot()
    {
        var handler = new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(SampleOpenMeteoJson, Encoding.UTF8, "application/json")
            });

        using var httpClient = new HttpClient(handler);
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var service = new HellerupWeatherService(httpClient, cache, NullLogger<HellerupWeatherService>.Instance);

        var pill = await service.GetHellerupForecastAsync(new DateTime(2026, 11, 28, 10, 0, 0));

        Assert.NotNull(pill);
        Assert.Equal(6, pill.TemperatureC);
        Assert.Equal("Light rain", pill.RainLabel);
        Assert.Equal("rain", pill.IconType);
        Assert.Equal("6°C · Light rain", pill.Summary);
    }

    [Fact]
    public async Task GetHellerupForecastAsync_CachesForecastAcrossCalls()
    {
        var handler = new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(SampleOpenMeteoJson, Encoding.UTF8, "application/json")
            });

        using var httpClient = new HttpClient(handler);
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var service = new HellerupWeatherService(httpClient, cache, NullLogger<HellerupWeatherService>.Instance);

        var first = await service.GetHellerupForecastAsync(new DateTime(2026, 11, 26, 17, 0, 0));
        var second = await service.GetHellerupForecastAsync(new DateTime(2026, 11, 28, 10, 0, 0));

        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.Equal(1, handler.CallCount);
    }

    [Fact]
    public async Task GetHellerupForecastAsync_ReturnsNullOnServerErrorOrException()
    {
        var errorHandler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));
        using var errorClient = new HttpClient(errorHandler);
        using var errorCache = new MemoryCache(new MemoryCacheOptions());
        var errorService = new HellerupWeatherService(errorClient, errorCache, NullLogger<HellerupWeatherService>.Instance);

        var errorResult = await errorService.GetHellerupForecastAsync(new DateTime(2026, 11, 26, 17, 0, 0));
        Assert.Null(errorResult);

        var throwingHandler = new StubHttpMessageHandler(_ => throw new HttpRequestException("Network down"));
        using var throwingClient = new HttpClient(throwingHandler);
        using var throwingCache = new MemoryCache(new MemoryCacheOptions());
        var throwingService = new HellerupWeatherService(throwingClient, throwingCache, NullLogger<HellerupWeatherService>.Instance);

        var throwingResult = await throwingService.GetHellerupForecastAsync(new DateTime(2026, 11, 26, 17, 0, 0));
        Assert.Null(throwingResult);
    }

    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;

        public int CallCount { get; private set; }

        public StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        {
            _responder = responder;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            CallCount++;
            return Task.FromResult(_responder(request));
        }
    }
}
