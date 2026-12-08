using System.Globalization;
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

    public IActionResult Index(string? category, string? month)
    {
        IQueryable<Transaction> query = _db.Transactions;
        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(t => t.Category == category);
        }

        if (!string.IsNullOrWhiteSpace(month) &&
            DateOnly.TryParseExact(month + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly start))
        {
            DateOnly end = start.AddMonths(1);
            query = query.Where(t => t.Date >= start && t.Date < end);
        }
        var transactions = query.OrderByDescending(t => t.Date).ToList();
        ViewData["Categories"] = _db.Transactions.Select(t => t.Category).Distinct().OrderBy(c => c).ToList();
        ViewData["Category"] = category;
        ViewData["Month"] = month;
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