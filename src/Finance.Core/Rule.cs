namespace Finance.Core;

public class Rule
{
    public int Id { get; set; }
    public string Keyword { get; private set; }

    public string Category { get; private set; }

    //Lower number means higher priority
    public int Priority { get; private set; }
    
    public Rule(string keyword, string category, int priority)
    {
        Keyword = keyword;
        Category = category;
        Priority = priority;
    }

    //checks if the description contains an case invariant keyword
    public bool Matches(Transaction transaction)
    {
        return (transaction.Description.Contains(Keyword, StringComparison.OrdinalIgnoreCase));
    }
}

