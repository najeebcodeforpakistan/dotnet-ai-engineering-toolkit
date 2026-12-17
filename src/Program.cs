using System.Text.RegularExpressions;

var pages = new[] {
    new Page("manual", 3, "A return requires the original receipt."),
    new Page("manual", 7, "Refunds take five working days."),
    new Page("terms", 7, "Shipping is free above fifty dollars.")
};
var index = new EvidenceIndex(pages);
var query = args.Length == 0 ? "How long do refunds take?" : string.Join(" ", args);
var sources = index.Search(query);
if (sources.Count == 0) Console.WriteLine("No matching evidence.");
foreach (var hit in sources)
    Console.WriteLine($"[{hit.Page.Document} p.{hit.Page.Number}] {hit.Page.Text}");

public record Page(string Document, int Number, string Text);
public record Hit(Page Page, double Score);
public record Citation(string Document, int Number, string Quote);

public sealed class EvidenceIndex
{
    private readonly (Page Page, HashSet<string> Terms)[] entries;

    public EvidenceIndex(IEnumerable<Page> pages)
    {
        entries = pages.Select(p => (p, Tokens(p.Text))).ToArray();
        if (entries.Select(e => (e.Page.Document, e.Page.Number)).Distinct().Count() != entries.Length)
            throw new ArgumentException("Duplicate document and page number.", nameof(pages));
    }

    public IReadOnlyList<Hit> Search(string query, int limit = 3)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(limit);
        var terms = Tokens(query);
        if (terms.Count == 0) return [];
        return entries.Select(e => new Hit(e.Page,
                (double)terms.Count(e.Terms.Contains) / terms.Count))
            .Where(h => h.Score > 0)
            .OrderByDescending(h => h.Score)
            .ThenBy(h => h.Page.Document, StringComparer.Ordinal)
            .ThenBy(h => h.Page.Number)
            .Take(limit).ToArray();
    }

    // Verify only against evidence actually provided in this turn.
    public static bool ContainsQuote(IEnumerable<Hit> evidence, Citation claim) =>
        !string.IsNullOrWhiteSpace(claim.Quote) && evidence.Any(h =>
            h.Page.Document == claim.Document && h.Page.Number == claim.Number &&
            h.Page.Text.Contains(claim.Quote, StringComparison.Ordinal));

    private static HashSet<string> Tokens(string text) =>
        Regex.Matches(text, @"[\p{L}\p{Nd}]+").Select(m => m.Value.ToLowerInvariant())
            .Where(t => t is not ("a" or "the" or "is" or "how" or "do" or "long"))
            .ToHashSet(StringComparer.Ordinal);
}
