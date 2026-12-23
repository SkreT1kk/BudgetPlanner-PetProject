using System;
using BudgetPlanerWeb.Data;
using PageModel = Microsoft.AspNetCore.Mvc.RazorPages.PageModel;
using Microsoft.AspNetCore.Mvc;



public class EditModel : PageModel
{
    private readonly BudgetContext _context;

    public EditModel(BudgetContext context)
    {
        _context = context;
    }
    
    [BindProperty]
    public BudgetEntry? Entry { get; set; }
   

    public IActionResult OnGet(int id)
    {
        var entry = _context.BudgetEntries.FirstOrDefault(e => e.id == id);
        if (entry == null)
        {
            
            return RedirectToPage("/Index");
        }
        else
        {
            Entry = entry;
        }
        return Page();
    }

    public IActionResult OnPost()
    {
        if (Entry != null )
        {
            if (Entry.income < 0 || Entry.expenses < 0 || Entry.savings < 0 || Entry.foodExpenses < 0 || Entry.transportExpenses < 0)
            {
                ModelState.AddModelError(string.Empty, "Ошибка: отрицательные значения недопустимы.");
                return Page();
            }

            if (ModelState.IsValid == false)
            {
                return Page();
            }
            
            var existingEntry = _context.BudgetEntries.FirstOrDefault(e => e.id == Entry.id);
            if (existingEntry != null)
            {
                existingEntry.income = Entry.income;
                existingEntry.expenses = Entry.expenses;
                existingEntry.savings = Entry.savings;
                existingEntry.foodExpenses = Entry.foodExpenses;
                existingEntry.transportExpenses = Entry.transportExpenses;

                _context.SaveChanges();
            }
            return RedirectToPage("/Index");
        }
        else
        {
            return Page();
        }
    }
}