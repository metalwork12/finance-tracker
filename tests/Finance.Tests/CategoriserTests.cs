using Finance.Core;
namespace Finance.Tests;

public class CategoriserTests
{
    [Fact]
    public void Categoriser_NoMatch_ReturnsUncategorised()
    {
        Rule rule1 = new Rule("TESCO PETROL", "Travel", 1);
        Rule rule2 = new Rule("TESCO", "Groceries", 2);
        Rule rule3 = new Rule("Joe's Cafe", "Eating Out", 3);
        IEnumerable<Rule> rules =  new[] { rule1, rule2, rule3 };
        Categoriser categoriser = new Categoriser(rules);
        Transaction transaction = new Transaction(new DateOnly(2026, 11, 5), "WeatherSpoons", 1);
        Assert.Equal("Uncategorised", categoriser.Categorise(transaction));
    }

    [Fact]
    public void Categoriser_OneMatch_ReturnsMatch()
    {
        Rule rule1 = new Rule("TESCO PETROL", "Travel", 1);
        Rule rule2 = new Rule("TESCO", "Groceries", 2);
        Rule rule3 = new Rule("Joe's Cafe", "Eating Out", 3);
        IEnumerable<Rule> rules =  new[] { rule1, rule2, rule3 };
        Categoriser categoriser = new Categoriser(rules);
        Transaction transaction = new Transaction(new DateOnly(2026, 11, 5), "Joe's Cafe", 1);
        Assert.Equal("Eating Out", categoriser.Categorise(transaction));
    }

    [Fact]
    public void Categoriser_PartialMatch_ReturnsMatch()
    {
        Rule rule1 = new Rule("TESCO PETROL", "Travel", 1);
        Rule rule2 = new Rule("TESCO", "Groceries", 2);
        Rule rule3 = new Rule("Cafe", "Eating Out", 3);
        IEnumerable<Rule> rules =  new[] { rule1, rule2, rule3 };
        Categoriser categoriser = new Categoriser(rules);
        Transaction transaction = new Transaction(new DateOnly(2026, 11, 5), "Joe's Cafe", 1);
        Assert.Equal("Eating Out", categoriser.Categorise(transaction));
    }

    [Fact]
    public void Categoriser_TwoMatch_ReturnsLowestPriorityMatch()
    {
        Rule rule1 = new Rule("TESCO PETROL", "Travel", 2);
        Rule rule2 = new Rule("TESCO", "Groceries", 1);
        Rule rule3 = new Rule("Cafe", "Eating Out", 3);
        IEnumerable<Rule> rules =  new[] { rule1, rule2, rule3 };
        Categoriser categoriser = new Categoriser(rules);
        Transaction transaction = new Transaction(new DateOnly(2026, 11, 5), "TESCO", 1);
        Assert.Equal("Groceries", categoriser.Categorise(transaction));
        
    }
}