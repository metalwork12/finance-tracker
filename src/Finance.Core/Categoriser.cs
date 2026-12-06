namespace Finance.Core;

public class Categoriser : ICategoriser
{
    private List<Rule> _rules;

    public Categoriser(IEnumerable<Rule> rules)
    {
        _rules =  rules.OrderBy(r => r.Priority).ToList();
        
    }

    public string Categorise(Transaction transaction)
    {
        foreach (Rule  rule in _rules)
        {
            if (rule.Matches(transaction))
            {
                return rule.Category;
            }

        }

        return "Uncategorised";
    }

    public void CategoriseAll(IEnumerable<Transaction> transactions)
    {
        foreach (Transaction transaction in transactions)
        {
            transaction.Category = Categorise(transaction);
        }
    }
}