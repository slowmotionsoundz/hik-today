using System.Globalization;

namespace HIKToday.Web.Services;

/// <summary>
/// Formats session dates so parents see both the relative day and calendar date at a glance.
/// </summary>
public static class ScheduleDateFormatter
{
    public static string FormatDayLabel(DateTime startTime, DateTime today)
    {
        var dayDiff = (startTime.Date - today.Date).Days;
        var calendarDate = startTime.ToString("d MMM", CultureInfo.InvariantCulture);

        return dayDiff switch
        {
            0 => $"Today, {calendarDate}",
            1 => $"Tomorrow, {calendarDate}",
            _ => startTime.ToString("ddd d MMM", CultureInfo.InvariantCulture)
        };
    }
}
