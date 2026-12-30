namespace HIKToday.Web.Services;

/// <summary>
/// Maps live Open-Meteo weather summary text (and season) to a subtle hero card mood and packing hint.
/// </summary>
public static class WeatherHeroHelper
{
    public readonly record struct HeroWeatherMood(string Mood, string? GearHint, string? PlayerImage);

    public static HeroWeatherMood Resolve(string? weatherSummary, int? month = null)
    {
        var currentMonth = month ?? DateTime.Today.Month;
        if (string.IsNullOrWhiteSpace(weatherSummary))
        {
            return currentMonth is 9 or 10 or 11
                ? new("autumn", "Wear: Light jacket + joggers", "/images/weather/hik-player-breezy.png")
                : new("default", null, null);
        }

        var text = weatherSummary.ToLowerInvariant();

        if (text.Contains("storm") || text.Contains("thunder") || text.Contains("lightning"))
        {
            return new("storm", "Wear: Rain shell, watch for cover", "/images/weather/hik-player-rain.png");
        }

        if (text.Contains("snow") || text.Contains("sleet") || text.Contains("ice") || text.Contains("frost"))
        {
            return new("snow", "Wear: Beanie, gloves + base layer", "/images/weather/hik-player-snow.png");
        }

        if (text.Contains("rain") || text.Contains("drizzle") || text.Contains("shower"))
        {
            return new("rain", "Wear: Rain jacket + long pants", "/images/weather/hik-player-rain.png");
        }

        if (text.Contains("sun") || text.Contains("clear"))
        {
            return new("sunny", "Wear: Short kit + water", "/images/weather/hik-player-sunny.png");
        }

        if (currentMonth is 9 or 10 or 11 && text.Contains("dry"))
        {
            return new("autumn", "Wear: Light jacket + joggers", "/images/weather/hik-player-breezy.png");
        }

        if (text.Contains("cloud") || text.Contains("breez") || text.Contains("wind") || text.Contains("overcast") || text.Contains("fog"))
        {
            return new("cloudy", "Wear: Long sleeve + joggers", "/images/weather/hik-player-breezy.png");
        }

        return new("default", null, null);
    }
}
