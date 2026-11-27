namespace HIKToday.Web.Models.ViewModels;

/// <summary>
/// Plain-language Hellerup weather forecast summary for a single session card.
/// </summary>
public class WeatherPillViewModel
{
    public int TemperatureC { get; set; }
    public string WindLabel { get; set; } = string.Empty;
    public string RainLabel { get; set; } = string.Empty;
    public string IconType { get; set; } = "wind";
    public string Summary { get; set; } = string.Empty;
}
