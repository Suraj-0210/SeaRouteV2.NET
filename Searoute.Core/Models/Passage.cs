namespace Searoute.Core.Models;

/// <summary>
/// Represents major maritime passages that can be restricted during route calculation.
/// </summary>
public static class Passage
{
    public const string Babalmandab = "babalmandab";
    public const string Bosporus = "bosporus";
    public const string Gibraltar = "gibraltar";
    public const string Suez = "suez";
    public const string Panama = "panama";
    public const string Ormuz = "ormuz";
    public const string Northwest = "northwest";
    public const string Malacca = "malacca";
    public const string Sunda = "sunda";
    public const string Chili = "chili";
    public const string SouthAfrica = "south_africa";
    public const string Bering = "bering";

    private static readonly HashSet<string> ValidPassages = new()
    {
        Babalmandab, Bosporus, Gibraltar, Suez, Panama, Ormuz,
        Northwest, Malacca, Sunda, Chili, SouthAfrica, Bering
    };

    /// <summary>
    /// Gets all valid passage names.
    /// </summary>
    public static IReadOnlySet<string> GetValidPassages() => ValidPassages;

    /// <summary>
    /// Filters a collection to only include valid passage names.
    /// </summary>
    public static IEnumerable<string> FilterValidPassages(IEnumerable<string?> passages)
    {
        return passages
            .Where(p => p != null && ValidPassages.Contains(p))
            .Distinct()!;
    }

    /// <summary>
    /// Validates if a passage name is valid.
    /// </summary>
    public static bool IsValid(string? passage) => 
        passage != null && ValidPassages.Contains(passage);
}
