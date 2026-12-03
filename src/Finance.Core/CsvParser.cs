namespace Finance.Core;
using System.Globalization;

public class CsvParser
{
    public Transaction? ParseLine(string csvLine)
    {
        string[] fields  = csvLine.Split(',');
        if (fields.Length != 3)
        {
            return null;
        }

        DateOnly date = DateOnly.ParseExact(fields[0],"dd/MM/yyyy",CultureInfo.InvariantCulture);
        string description = fields[1].Trim();
        decimal amount = decimal.Parse(fields[2], CultureInfo.InvariantCulture);
        
        Transaction transaction = new Transaction(date, description, amount);
        return transaction;
    }

    public List<Transaction> ParseLines(IEnumerable<string> lines)
    {
        List<Transaction> transactions = new List<Transaction>();
        //skip header line
        lines = lines.Skip(1);
        foreach (string line in lines)
        {
            
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            Transaction? transaction = ParseLine(line);
            if (transaction != null )
            {
                transactions.Add(transaction);
            }
        }   

        return transactions;
    }

    public List<Transaction> ParseFile(string filePath)
    {
        IEnumerable<string> lines = File.ReadLines(filePath);
        List<Transaction> transactions = ParseLines(lines);
        return transactions;
    }
}