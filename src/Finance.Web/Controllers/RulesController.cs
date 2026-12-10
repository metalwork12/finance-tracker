using System.Diagnostics;
using Finance.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Finance.Web.Models;
using Finance.Core;

namespace Finance.Web.Controllers;


public class RulesController : Controller
{
    private readonly FinanceDbContext _db;
    
    public RulesController(FinanceDbContext db)
    {
        _db = db;
    }

    //when the page loads fetch rules
    public IActionResult Index()
    {
        List<Rule> rules = _db.Rules.OrderBy(x => x.Priority).ToList();
        
        return View(rules);
    }

    public IActionResult Upload()
    {
        return View();
    }
    
    //recieve the uploaded file
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Upload(string keyword, string category, int priority)
    {
        
        if (keyword is null || category is null || priority <= 0)
        {
            TempData["Error"] = "bad input";
            return (RedirectToAction("Index"));
        }

       

        
    
            if(_db.Rules.Any(x => x.Keyword == keyword &&  x.Category == category)){
                TempData["Error"] = "duplicate";
            }
            else{
                
                _db.Rules.Add(new Rule(keyword, category, priority));
                TempData["Message"] = "success";

                
            }
        
 
        _db.SaveChanges();
        return (RedirectToAction("Index"));

    }
    
}