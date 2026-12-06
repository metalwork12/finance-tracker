using Microsoft.AspNetCore.Mvc;
using Finance.Web.Data;
namespace Finance.Web.Controllers;

public class TransactionsController : Controller
{
    private readonly FinanceDbContext _db;
    public TransactionsController(FinanceDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var transactions = _db.Transactions.OrderByDescending(t => t.Date).ToList();
        return View(transactions);
    }
}