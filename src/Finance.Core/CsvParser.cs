using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Finance.Core;
using System.Globalization;

public class CsvParser : IStatementParser
{



    public bool TryParseLine(string csvLine, [NotNullWhen(true)] out Transaction? transaction, [NotNullWhen(false)] out string? error)
    {
        List<string> fields  = CsvParser.Split(csvLine);
        //checks correct amount of fields found
        if (fields.Count != 3)
        {
            transaction = null;
            error = "Expected 3 fields but got " + fields.Count;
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

    public static List<string> Split(string line)
    {
        StringBuilder stringBuilder = new StringBuilder();
        bool inQuotes = false;
        List<String> splitLine = new List<string>();
        foreach (char c in line)
        {
            if (c  == '"')
            {
                inQuotes = !inQuotes; 
            }    
            else if (c == ',' && !inQuotes)
            {
                splitLine.Add(stringBuilder.ToString());
                stringBuilder.Clear();
            }
            else
            {
                stringBuilder.Append(c);
            }
        }
        splitLine.Add(stringBuilder.ToString());
        
        return splitLine;
        
    }

    public ImportResult Parse(TextReader reader)
    {
        List<string> lines = new List<string>();
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            lines.Add(line);
        }
        return ParseLines(lines);
    }

}

