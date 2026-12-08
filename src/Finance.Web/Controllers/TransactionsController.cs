using System.Diagnostics;
using Finance.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Finance.Web.Models;
using Finance.Core;

namespace Finance.Web.Controllers;


public class TransactionsController : Controller
{
    private readonly FinanceDbContext _db;
    
    public TransactionsController(FinanceDbContext db)
    {
        _db = db;
    }

    //when the page loads fetch transactions
    public IActionResult Index()
    {
        List<Transaction> transactions = _db.Transactions.OrderByDescending(x => x.Date).ToList();
        
        return View(transactions);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}