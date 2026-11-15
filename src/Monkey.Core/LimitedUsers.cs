namespace Monkey.Core;

/// <summary>
/// De lokale accounts die Monkey beperkt. Alle andere accounts worden door de
/// dienst niet geteld of afgemeld, en de agent start er niet.
/// </summary>
public static class LimitedUsers
{
    // Windows-gebruikersnamen zijn hoofdletterongevoelig: het account heet "Games".
    private static readonly HashSet<string> Names = new(StringComparer.OrdinalIgnoreCase)
    {
        "games",
    };

    /// <summary>
    /// Hoort deze gebruiker bij de beperkte accounts? Een eventueel
    /// domein-voorvoegsel ("PC\games") wordt genegeerd.
    /// </summary>
    public static bool Contains(string? userName)
    {
        if (string.IsNullOrWhiteSpace(userName)) return false;

        var slash = userName.LastIndexOf('\\');
        var name = slash >= 0 ? userName[(slash + 1)..] : userName;
        return Names.Contains(name.Trim());
    }
}
