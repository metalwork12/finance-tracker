namespace Finance.Core;

public class Rule
{
    public string Keyword { get; }

    public string Category { get;}

    //Lower number means higher priority
    public int Priority { get; }
    
    public Rule(string keyWord, string category, int priority)
    {
        Keyword = keyWord;
        Category = category;
        Priority = priority;
    }

    //checks if the description contains an case invariant keyword
    public bool Matches(Transaction transaction)
    {
        return (transaction.Description.Contains(Keyword, StringComparison.OrdinalIgnoreCase));
    }
}

