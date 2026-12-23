using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BudgetPlanerWeb.Data;
using System.Dynamic;
using System.Globalization;

namespace BudgetPlanerWeb.Pages;

public class IndexModel : PageModel

{
    public List<BudgetEntry> History {get; set;} = new List<BudgetEntry>();
    private readonly BudgetContext _context;
    public IndexModel(BudgetContext context)
    {   
        _context = context;
    }
    public void OnPost(int? income, int? expenses, int? savings, int? foodExpenses, int? transportExpenses)
    {
        ViewData["Income"] = income;
        ViewData["Expenses"] = expenses;
        ViewData["Savings"] = savings;
        ViewData["FoodExpenses"] = foodExpenses;
        ViewData["TransportExpenses"] = transportExpenses;

            if (income == null || expenses == null || savings == null || foodExpenses == null || transportExpenses == null)
            {
                ViewData["Error"] = "Ошибка: все поля должны быть заполнены.";
                LoadHistory();
                return;
            }
            if (income < 0 || expenses < 0 || savings < 0 || foodExpenses < 0 || transportExpenses < 0)
            {
                ViewData["Error"] = "Ошибка: отрицательные значения недопустимы.";
                LoadHistory();
                return;
            }


        BudgetEntry entry = new BudgetEntry
        {
            income = income.Value,
            expenses = expenses.Value + (foodExpenses ?? 0) + (transportExpenses ?? 0), // Добавляем расходы на еду и транспорт к общим расходам
            foodExpenses = foodExpenses ?? 0,
            transportExpenses = transportExpenses,
            savings = savings.Value,
            CreatedAt = DateTime.Now
        };
        _context.BudgetEntries.Add(entry);
        _context.SaveChanges();

        LoadHistory();

        int total = entry.Remaining;

        if(total < 0)
        {
            ViewData["Shortfall"] = Math.Abs(total);
            return;
        }
        else
        {
            ViewData["Total"] = total;
        }
        
    }
    
    public void OnGet(string? month)
    {
        ViewData["HistoryMonth"] = month;
        if (DateTime.TryParseExact(month + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedMonth))
        {
            var nextMonth = parsedMonth.AddMonths(1);
            LoadHistory(parsedMonth, nextMonth);
        }
        else
        {
            LoadHistory();
        }
        
    }

    public void LoadHistory(DateTime? from = null, DateTime? to = null)
    {
        var query = _context.BudgetEntries.AsQueryable();
        if (from.HasValue && to.HasValue)
        {
            query = query.Where(e => e.CreatedAt >= from.Value && e.CreatedAt < to.Value);
        }
        History = query.OrderByDescending(e => e.CreatedAt).ToList();
    }
    
    public IActionResult OnPostDelete(int id)
    {
        var entryToDelete = _context.BudgetEntries.FirstOrDefault(e => e.id == id);
        if (entryToDelete != null)
        {
            _context.BudgetEntries.Remove(entryToDelete);
            _context.SaveChanges();
        }
        return RedirectToPage();
    }
}
