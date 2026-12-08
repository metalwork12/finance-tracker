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

    public IActionResult Upload()
    {
        return View();
    }
    
    //recieve the uploaded file
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Upload(IFormFile file)
    {
        
        if (file is null || file.Length == 0)
        {
            TempData["Error"] = "File is empty";
            return View();
        }

        CsvParser parser = new CsvParser();
        ImportResult importResult= parser.Parse( new StreamReader(file.OpenReadStream()));
        int duplicateCount = 0;
        Categoriser categoriser = new Categoriser(_db.Rules);
        categoriser.CategoriseAll(importResult.Transactions);
        
        foreach (Transaction transaction in importResult.Transactions)
        {
            if(_db.Transactions.Any(x => x.Date == transaction.Date && x.Amount == transaction.Amount && x.Description == transaction.Description)){
                duplicateCount++;
            }
            else{
                
                _db.Transactions.Add(transaction);
            }
        
            
        }
        _db.SaveChanges();
        TempData["Message"] = $"{importResult.Transactions.Count- duplicateCount} transactions, {duplicateCount} duplicates, {importResult.Errors.Count} errors";
        return (RedirectToAction("Index"));

    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}