namespace HIKToday.Web.Services;

/// <summary>
/// Shared constants and formatting for connecting parent accounts to their player name and jersey number.
/// </summary>
public static class PlayerProfileHelper
{
    public const string PlayerNameClaim = "player_name";
    public const string JerseyNumberClaim = "jersey_number";

    public static string FormatDisplayName(string? playerName, string? jerseyNumber, string fallback)
    {
        var name = playerName?.Trim();
        var jersey = jerseyNumber?.Trim().TrimStart('#');

        if (string.IsNullOrWhiteSpace(name))
        {
            return fallback;
        }

        return string.IsNullOrWhiteSpace(jersey)
            ? name
            : $"{name} #{jersey}";
    }
}
