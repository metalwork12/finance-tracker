namespace Finance.Core;
public class Transaction
{
    public int Id {get; set; }
    public DateOnly Date { get; set; }
    public string Description { get; set; } 
    public decimal Amount { get; set; }
    public string Category { get; set; }= "Uncategorised";

    public Transaction(DateOnly date, string description, decimal amount)
    {
        
        Date = date; 
        
        Description = description;
        Amount = amount;
    }

}