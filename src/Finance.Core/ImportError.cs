namespace Finance.Core;

public class ImportError
{
    public int RowNumber { get; set;}
    public string Content { get; set; }
    public string Reason { get; set; }

    public ImportError(int rowNumber, string content, string reason)
    {
        RowNumber = rowNumber;
        Content = content;
        Reason = reason;
    }

    
}