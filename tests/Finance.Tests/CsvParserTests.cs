using Finance.Core;
namespace Finance.Tests;

public class CsvParserTests
{
    //Parsing individual lines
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
    
    //Parsing multiple lines

    [Fact]
    public void ParseLines_ValidLines_ReturnsTransactions()
    {
        string[] lines =
        {
            "Date,Description,Amount",
            "01/11/2026,TESCO STORES,-23.45",
            "02/11/2026,SALARY,1200.00",
            "03/11/2026,NETFLIX,-10.99",
        };
        CsvParser parser = new CsvParser();
        List<Transaction> transactions = parser.ParseLines(lines);
        Assert.Equal(3, transactions.Count);
    }

    [Fact]
    public void ParseLines_OnlyHeader_ReturnsEmptyTransactions()
    {
        string[] lines =
        {
            "Date,Description,Amount",
        };
        CsvParser parser = new CsvParser();
        List<Transaction> transactions = parser.ParseLines(lines);
        Assert.Empty(transactions);
    }
    
    [Fact]
    public void ParseLines_OneGoodOneBad_ReturnsOneTransactions()
    {
        string[] lines =
        {
            "Date,Description,Amount",
            "01/11/2026,TESCO STORES,-23.45",
            "02/11/2026,SALARY",
        };
        CsvParser parser = new CsvParser();
        List<Transaction> transactions = parser.ParseLines(lines);
        Assert.Equal(1, transactions.Count);
    }

    public void ParseLines_OneGoodOneEmpty_ReturnsOneTransactions()
    {
        string[] lines =
        {
            "Date,Description,Amount",
            "",
            "03/11/2026,NETFLIX,-10.99",
        };
        CsvParser parser = new CsvParser();
        List<Transaction> transactions = parser.ParseLines(lines);
        Assert.Equal(1, transactions.Count);
    }
    
    
}