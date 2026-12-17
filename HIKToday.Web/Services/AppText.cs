using System.Globalization;

namespace HIKToday.Web.Services;

/// <summary>
/// Lightweight English/Danish UI text lookup driven by the active ASP.NET UI culture.
/// </summary>
public static class AppText
{
    private static readonly Dictionary<string, string> Danish = new(StringComparer.Ordinal)
    {
        ["Today"] = "I dag",
        ["Teams"] = "Hold",
        ["Add"] = "Tilføj",
        ["Me"] = "Mig",
        ["New Event"] = "Ny træning/kamp",
        ["+ New event"] = "+ Ny aftale",
        ["Sync XPS"] = "Synk XPS",
        ["Pitches"] = "Baner",
        ["Roles"] = "Roller",
        ["All"] = "Alle",
        ["Changed"] = "Ændret",
        ["Confirmed"] = "Bekræftet",
        ["Cancelled"] = "Aflyst",
        ["Search pitch or note..."] = "Søg efter bane eller note...",
        ["Going"] = "Deltager",
        ["going"] = "deltager",
        ["Can't make it"] = "Kan ikke",
        ["Update"] = "Ret",
        ["Upcoming"] = "Kommende",
        ["Next up"] = "Næste",
        ["No sessions match your filter"] = "Ingen træninger matcher dit filter",
        ["Clear filters"] = "Ryd filtre",
        ["No upcoming sessions scheduled"] = "Ingen kommende træninger endnu",
        ["Check back later or ask a coach to add a session."] = "Tjek igen senere, eller bed en træner tilføje en træning.",
        ["Load Demo Week"] = "Indlæs demouge",
        ["Account"] = "Konto",
        ["Guest"] = "Gæst",
        ["No default team selected"] = "Intet standardhold valgt",
        ["My Teams"] = "Mine hold",
        ["Pick your default team so Today opens straight to your sessions."] = "Vælg dit standardhold, så I dag åbner direkte på dit hold.",
        ["Manage teams"] = "Vælg hold",
        ["Coach tools"] = "Trænerværktøj",
        ["New event"] = "Ny aftale",
        ["Log out"] = "Log ud",
        ["Log in"] = "Log ind",
        ["Register"] = "Opret bruger",
        ["Language"] = "Sprog",
        ["Privacy"] = "Privatliv",
        ["You're going"] = "Du deltager",
        ["Got it, you can't make it"] = "Noteret, du kan ikke deltage",
        ["Now"] = "Nu",
        ["Tomorrow"] = "I morgen",
        ["All teams"] = "Alle hold",
        ["All HIK Teams"] = "Alle HIK hold",
        ["My Player"] = "Min spiller",
        ["Shown on session rosters when you tap Going."] = "Vises på deltagerlisten, når du trykker Deltager.",
        ["Player name"] = "Spillernavn",
        ["Jersey #"] = "Trøjenr.",
        ["Save player"] = "Gem spiller"
    };

    public static bool IsDanish =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("da", StringComparison.OrdinalIgnoreCase);

    public static string T(string english)
    {
        if (!IsDanish)
        {
            return english;
        }

        return Danish.TryGetValue(english, out var da) ? da : english;
    }
}
