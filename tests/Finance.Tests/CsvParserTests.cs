using Finance.Core;
namespace Finance.Tests;

public class CsvParserTests
{
    // Parsing individual lines

    [Fact]
    public void TryParseLine_ValidLine_ReturnsTrueAndTransaction()
    {
        string line = "01/11/2026,TESCO STORES,-23.45";
        CsvParser parser = new CsvParser();

        bool success = parser.TryParseLine(line, out Transaction? transaction, out string? error);

        Assert.True(success);
        Assert.Null(error);
        Assert.NotNull(transaction);
        Assert.Equal(new DateOnly(2026, 11, 1), transaction.Date);
        Assert.Equal("TESCO STORES", transaction.Description);
        Assert.Equal(-23.45m, transaction.Amount);
    }

    [Fact]
    public void TryParseLine_TooFewFields_ReturnsFalseWithError()
    {
        string line = "01/11/2026,TESCO STORES";
        CsvParser parser = new CsvParser();

        bool success = parser.TryParseLine(line, out Transaction? transaction, out string? error);

        Assert.False(success);
        Assert.Null(transaction);
        Assert.NotNull(error);
    }

    [Fact]
    public void TryParseLine_InvalidDate_ReturnsFalseWithError()
    {
        string line = "32/13/2026,TESCO STORES,-23.45";
        CsvParser parser = new CsvParser();

        bool success = parser.TryParseLine(line, out Transaction? transaction, out string? error);

        Assert.False(success);
        Assert.Null(transaction);
        Assert.NotNull(error);
    }

    [Fact]
    public void TryParseLine_InvalidAmount_ReturnsFalseWithError()
    {
        string line = "01/11/2026,TESCO STORES,abc";
        CsvParser parser = new CsvParser();

        bool success = parser.TryParseLine(line, out Transaction? transaction, out string? error);

        Assert.False(success);
        Assert.Null(transaction);
        Assert.NotNull(error);
    }

    // Parsing multiple lines

    [Fact]
    public void ParseLines_ValidLines_ReturnsAllTransactions()
    {
        string[] lines =
        {
            "Date,Description,Amount",
            "01/11/2026,TESCO STORES,-23.45",
            "02/11/2026,SALARY,1200.00",
            "03/11/2026,NETFLIX,-10.99",
        };
        CsvParser parser = new CsvParser();

        ImportResult result = parser.ParseLines(lines);

        Assert.Equal(3, result.TransactionCount);
        Assert.Equal(0, result.ImportErrorCount);
    }

    [Fact]
    public void ParseLines_OnlyHeader_ReturnsEmptyResult()
    {
        string[] lines =
        {
            "Date,Description,Amount",
        };
        CsvParser parser = new CsvParser();

        ImportResult result = parser.ParseLines(lines);

        Assert.Empty(result.Transactions);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void ParseLines_OneGoodOneBad_RecordsErrorWithRowNumber()
    {
        string[] lines =
        {
            "Date,Description,Amount",
            "01/11/2026,TESCO STORES,-23.45",
            "02/11/2026,SALARY",
        };
        CsvParser parser = new CsvParser();

        ImportResult result = parser.ParseLines(lines);

        Assert.Single(result.Transactions);
        ImportError importError = Assert.Single(result.Errors);
        Assert.Equal(3, importError.RowNumber);
        Assert.Equal("02/11/2026,SALARY", importError.Content);
    }

    [Fact]
    public void ParseLines_OneGoodOneEmpty_SkipsBlankLineWithoutError()
    {
        string[] lines =
        {
            "Date,Description,Amount",
            "",
            "03/11/2026,NETFLIX,-10.99",
        };
        CsvParser parser = new CsvParser();

        ImportResult result = parser.ParseLines(lines);

        Assert.Single(result.Transactions);
        Assert.Empty(result.Errors);
    }

    //Split function tests
    [Fact]
    public void Split_ThreeGoodRegularFields_SplitCorrectly()
    {
        List<string>  expectedLines = ["01/11/2026", "TESCO STORES", "23.45"];
        string line = "01/11/2026,TESCO STORES,23.45";
        List<string>  lines = CsvParser.Split(line);
        Assert.Equal(expectedLines, lines);
    }

    [Fact]
    public void Split_SingleFieldWithSpeechMarks_NotSplit()
    { 
        List<string> expectedLines = ["Smith, John"];
        string line = "\"Smith, John\"";
        List<string>  lines = CsvParser.Split(line);
        Assert.Equal(expectedLines, lines);
    }

    [Fact]
    public void Split_MultipleFieldsOneWithSpeechMarks_SplitCorrectly()
    {
        List<string>  expectedLines = ["01/11/2026", "TESCO, STORES", "23.45"];
        string line = "01/11/2026,\"TESCO, STORES\",23.45";
        List<string> lines = CsvParser.Split(line);
        Assert.Equal(expectedLines, lines);
        
    }
    [Fact]
    public void Split_EmptyMiddleField_CorrectlySplit()
    {
        List<string>  expectedLines = ["01/11/2026", "", "23.46"];
        string line = "01/11/2026,\"\",23.46";
        List<string> lines = CsvParser.Split(line);
        Assert.Equal(expectedLines, lines);
    }

    [Fact]
    public void Split_SingleField_NoSplit()
    {
        List<string>  expectedLines = ["Test"];
        string line = "Test";
        List<string>  lines = CsvParser.Split(line);
        Assert.Equal(expectedLines, lines);
    }
}