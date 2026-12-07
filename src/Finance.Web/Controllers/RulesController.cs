using Finance.Core;
using Microsoft.AspNetCore.Mvc;
using Finance.Web.Data;
namespace Finance.Web.Controllers;

public class RulesController : Controller
{
    private readonly FinanceDbContext _db;
    public RulesController(FinanceDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var rules = _db.Rules.OrderByDescending(r => r.Priority).ToList();
        return View(rules);
    }

    public IActionResult Upload()
    {
        return View();
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Upload(string keyword, string category, int priority)
    {
        if (keyword == null || category == null || priority == null)
        {
            TempData["Message"] = "Missing category";
        }
        else
        {
            _db.Rules.Add(new Rule(keyword, category, priority));
            _db.SaveChanges();
        }
        return RedirectToAction("Index");

    }
}