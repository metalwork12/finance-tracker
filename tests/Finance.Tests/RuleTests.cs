using Finance.Core;

namespace Finance.Tests;

public class RuleTests
{
    [Fact]
    public void Matches_SimpleRule_ReturnsTrue()
    {
        Transaction transaction = new Transaction(new DateOnly(2026, 11, 5), "TFL", -6.80m);
        Rule rule = new Rule("TFL", "travel", 1);
        Assert.True(rule.Matches(transaction));
    }

    [Fact]
    public void Matches_SimpleRule_ReturnsFalse()
    {
        Transaction transaction = new Transaction(new DateOnly(2026, 11, 5), "TFL", -6.80m);
        Rule rule = new Rule("Store", "Groceries", 1);
        Assert.False(rule.Matches(transaction));
    }

    [Fact]
    public void Matches_DifferentCases_ReturnsTrue()
    {
        Transaction transaction = new Transaction(new DateOnly(2026, 11, 5), "TFL", -6.80m);
        Rule rule = new Rule("tfl", "travel", 1);
        Assert.True(rule.Matches(transaction));
    }
}