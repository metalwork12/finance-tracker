namespace Finance.Core;

public class ImportResult
{
    public List<Transaction> Transactions { get; }
    public List<ImportError> Errors { get; }
    public int ImportErrorCount => Errors.Count;
    public int TransactionCount => Transactions.Count;
    public ImportResult(List<Transaction> transactions, List<ImportError> errors)
    {
        Transactions = transactions;
        Errors = errors;
    
    }
}