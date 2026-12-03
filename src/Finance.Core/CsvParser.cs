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
}