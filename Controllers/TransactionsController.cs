using FinanceTracker.Data;
using FinanceTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Controllers;

public class TransactionsController(FinanceContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var transactions = await context.Transactions
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .ToListAsync();

        return View(transactions);
    }

    public IActionResult Create()
    {
        return View(new Transaction { Date = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Transaction transaction)
    {
        if (!ModelState.IsValid)
        {
            return View(transaction);
        }

        context.Transactions.Add(transaction);
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var transaction = await context.Transactions.FindAsync(id);
        if (transaction is null)
        {
            return NotFound();
        }

        return View(transaction);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Transaction transaction)
    {
        if (id != transaction.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(transaction);
        }

        context.Update(transaction);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var transaction = await context.Transactions.FirstOrDefaultAsync(t => t.Id == id);
        if (transaction is null)
        {
            return NotFound();
        }

        return View(transaction);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var transaction = await context.Transactions.FindAsync(id);
        if (transaction is not null)
        {
            context.Transactions.Remove(transaction);
            await context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
