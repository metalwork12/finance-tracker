using Finance.Core;
namespace Finance.Tests;

public class CsvParserTests
{
    [Fact]
    public void ParseLine_ValidLine_ReturnsTransaction()
    {
        string line = "01/11/2026,TESCO STORES,-23.45";
        CsvParser parser = new CsvParser();
        Transaction? transaction = parser.ParseLine(line);
        Assert.NotNull(transaction);
        Assert.Equal(new DateOnly(2026, 11, 1), transaction.Date);
        Assert.Equal("TESCO STORES", transaction.Description);
        Assert.Equal(-23.45m, transaction.Amount);
    }

    [Fact]
    public void ParseLine_TooFewFields_ReturnsNull()
    {
        string line = "01/11/2026,TESCO STORES";
        CsvParser parser = new CsvParser();
        Transaction? transaction = parser.ParseLine(line);
        Assert.Equal(transaction , null);
    }
    
}