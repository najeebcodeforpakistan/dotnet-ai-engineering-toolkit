public class EvidenceTests
{
    private readonly EvidenceIndex index = new([
        new Page("a", 2, "Refunds take five days."),
        new Page("b", 2, "Refunds require approval."),
        new Page("a", 5, "Taxes may apply.")]);

    [Fact]
    public void RankUsesDistinctTermsAndStableTieBreaks()
    {
        Assert.Equal("b", index.Search("REFUNDS refunds approval", 1).Single().Page.Document);
        Assert.Equal("a", index.Search("refunds")[0].Page.Document);
    }

    [Theory]
    [InlineData("!!!")]
    [InlineData("unrelated")]
    public void NoEvidenceMeansNoResult(string query) => Assert.Empty(index.Search(query));

    [Fact]
    public void RejectsInventedAndMisattributedQuotes()
    {
        var hits = index.Search("refunds");
        Assert.True(EvidenceIndex.ContainsQuote(hits, new("a", 2, "five days")));
        Assert.False(EvidenceIndex.ContainsQuote(hits, new("b", 2, "five days")));
        Assert.False(EvidenceIndex.ContainsQuote(hits, new("a", 2, "two days")));
        Assert.False(EvidenceIndex.ContainsQuote(hits, new("a", 5, "Taxes")));
    }
}
