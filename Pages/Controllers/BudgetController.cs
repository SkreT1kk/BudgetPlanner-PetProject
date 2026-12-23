using System;
using BudgetPlanerWeb.Data;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/budget")]

public class BudgetController : ControllerBase
{
   public readonly BudgetContext _context;
   
    public BudgetController(BudgetContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var entries = _context.BudgetEntries.ToList();
        return Ok(entries);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var entry = _context.BudgetEntries.FirstOrDefault(e => e.id == id);
        if (entry != null)
        {
            return Ok(entry);
        }
        return NotFound();
    }

    [HttpPost]
    public IActionResult Create(CreateBudgetEntryDto dto)
    {
       var entry = new BudgetEntry
        {
            CreatedAt = DateTime.Now,
            income = dto.income,
            expenses = dto.expenses,
            savings = dto.savings,
            foodExpenses = dto.foodExpenses,
            transportExpenses = dto.transportExpenses
        };

        _context.BudgetEntries.Add(entry);
        _context.SaveChanges();

        return CreatedAtAction(nameof(GetById), new { id = entry.id }, entry);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, CreateBudgetEntryDto dto)
    {
        var entry = _context.BudgetEntries.FirstOrDefault(e => e.id == id);
        if (entry == null)
        {
            return NotFound();
        }

        entry.income = dto.income;
        entry.expenses = dto.expenses;
        entry.savings = dto.savings;
        entry.foodExpenses = dto.foodExpenses;
        entry.transportExpenses = dto.transportExpenses;

        _context.SaveChanges();

        return Ok(entry);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var entry = _context.BudgetEntries.FirstOrDefault(e => e.id == id);
        if (entry == null)
        {
            return NotFound();
        }

        _context.BudgetEntries.Remove(entry);
        _context.SaveChanges();

        return NoContent();
    }
}