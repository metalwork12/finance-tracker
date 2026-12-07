using Finance.Core;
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

    public IActionResult Upload()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return View();
        }
        
        using var reader = new StreamReader(file.OpenReadStream());
        CsvParser parser = new CsvParser();
        ImportResult importResult= parser.Parse(reader);
        var rules = _db.Rules.ToList();
        new Categoriser(rules).CategoriseAll(importResult.Transactions);
        int duplicateCount = 0;
        foreach (Transaction transaction in importResult.Transactions)
        {
            if (_db.Transactions.Any(t =>
                    t.Date == transaction.Date && t.Amount == transaction.Amount &&
                    t.Description == transaction.Description))
            {
                duplicateCount++;
            }
            else
            {
                _db.Transactions.Add(transaction);
            }

        }
        _db.SaveChanges();
        TempData["Message"] = $"{importResult.TransactionCount - duplicateCount} imported, {importResult.ImportErrorCount} skipped, {duplicateCount} duplicates";
        return RedirectToAction("Index");
    }
    

}