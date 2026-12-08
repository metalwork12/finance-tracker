using Finance.Core;
using Microsoft.EntityFrameworkCore;

namespace Finance.Web.Data;

public class FinanceDbContext : DbContext
{
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Rule> Rules => Set<Rule>();
    public FinanceDbContext(DbContextOptions<FinanceDbContext> options ):base(options)
    {

    }
}