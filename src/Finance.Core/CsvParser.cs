using System.Diagnostics.CodeAnalysis;

namespace Finance.Core;
using System.Globalization;

public class CsvParser : IStatementParser
{

    public ImportResult Parse(TextReader reader)
    {
        string? line;
        List<string> lines = new List<string>();
        while ((line = reader.ReadLine()) is not null)
        {
            lines.Add(line);
            
        }

        return ParseLines(lines);
    }

    public bool TryParseLine(string csvLine, [NotNullWhen(true)] out Transaction? transaction, [NotNullWhen(false)] out string? error)
    {
        string[] fields  = csvLine.Split(',');
        //checks correct amount of fields found
        if (fields.Length != 3)
        {
            transaction = null;
            error = "Expected 3 fields but got " + fields.Length;
            return false;
        }
        //checks date is correct format
        if (!DateOnly.TryParseExact(fields[0], "dd/MM/yyyy", CultureInfo.InvariantCulture,DateTimeStyles.None, out DateOnly date))
        {
            transaction = null;
            error = "Invalid date " + fields[0] + ", expected dd/MM/yyyy";
            return false;
        }
        
        string description = fields[1].Trim();
        //checks amount is correct format
        if (!Decimal.TryParse(fields[2], NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount))
        {
            transaction = null;
            error = "Invalid amount " + fields[2];
            return false;
        }
        transaction = new Transaction(date, description, amount);
        error = null;
        return true;
    }

    public ImportResult ParseLines(IEnumerable<string> lines)
    {   
        
        int rowNumber = 1;
        List<Transaction> transactions = new List<Transaction>();
        List<ImportError> errors = new List<ImportError>();
        //skip header line
        lines = lines.Skip(1);
        foreach (string line in lines)
        {   
            rowNumber++;
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }
            

            if(TryParseLine(line, out Transaction? transaction, out string? error)){
                transactions.Add(transaction);
            }
            else
            {
                ImportError importError = new ImportError(rowNumber, line, error);
                errors.Add(importError);
            }
        }
        return new ImportResult(transactions, errors);
        

    }

    public ImportResult ParseFile(string filePath)
    {
        IEnumerable<string> lines = File.ReadLines(filePath);
        ImportResult importResult = ParseLines(lines);
        return importResult;
    }
}