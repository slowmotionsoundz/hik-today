using HIKToday.Web.Models.ViewModels;

namespace HIKToday.Web.Services;

/// <summary>
/// Provides live Hellerup weather forecasts for outdoor HIK sessions.
/// </summary>
public interface IWeatherService
{
    Task<WeatherPillViewModel?> GetHellerupForecastAsync(DateTime startTime, CancellationToken cancellationToken = default);
}
