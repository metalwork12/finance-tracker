namespace Finance.Core;

public interface ICategoriser
{
     string Categorise(Transaction transaction);
     public void CategoriseAll(IEnumerable<Transaction> transactions);
}