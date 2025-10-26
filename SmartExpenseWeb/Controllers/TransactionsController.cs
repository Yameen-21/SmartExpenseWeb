using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartExpenseWeb.Data;
using SmartExpenseWeb.Models;
using System;
using System.Security.Claims;


namespace SmartExpenseWeb.Controllers
{
    [Authorize]
    public class TransactionsController(AppDbContext db) : Controller
    {
        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public async Task<IActionResult> Index(int? month, int? year, string? type)
        {
            var now = DateTime.UtcNow;
            int m = month ?? now.Month;
            int y = year ?? now.Year;

            var q = db.Transactions
                .Include(t => t.Category)
                .Where(t => t.UserId == CurrentUserId && t.Date.Month == m && t.Date.Year == y);

            if (!string.IsNullOrWhiteSpace(type))
            {
                if (type.Equals("income", StringComparison.OrdinalIgnoreCase))
                    q = q.Where(t => t.Type == TransactionType.Income);
                else if (type.Equals("expense", StringComparison.OrdinalIgnoreCase))
                    q = q.Where(t => t.Type == TransactionType.Expense);
            }

            ViewBag.Month = m; ViewBag.Year = y; ViewBag.Type = type;
            return View(await q.OrderByDescending(t => t.Date).ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await db.Categories.Where(c => c.UserId == CurrentUserId).ToListAsync();
            return View(new Transaction { Date = DateTime.UtcNow });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Transaction model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await db.Categories.Where(c => c.UserId == CurrentUserId).ToListAsync();
                return View(model);
            }

            if (!await db.Categories.AnyAsync(c => c.Id == model.CategoryId && c.UserId == CurrentUserId))
            {
                ModelState.AddModelError("", "Invalid category.");
                ViewBag.Categories = await db.Categories.Where(c => c.UserId == CurrentUserId).ToListAsync();
                return View(model);
            }

            model.UserId = CurrentUserId;
            db.Transactions.Add(model);
            await db.SaveChangesAsync();
            TempData["ok"] = "Transaction added.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var t = await db.Transactions.FirstOrDefaultAsync(x => x.Id == id && x.UserId == CurrentUserId);
            if (t is null) return NotFound();
            ViewBag.Categories = await db.Categories.Where(c => c.UserId == CurrentUserId).ToListAsync();
            return View(t);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Transaction model)
        {
            var t = await db.Transactions.FirstOrDefaultAsync(x => x.Id == model.Id && x.UserId == CurrentUserId);
            if (t is null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await db.Categories.Where(c => c.UserId == CurrentUserId).ToListAsync();
                return View(model);
            }

            if (!await db.Categories.AnyAsync(c => c.Id == model.CategoryId && c.UserId == CurrentUserId))
            {
                ModelState.AddModelError("", "Invalid category.");
                ViewBag.Categories = await db.Categories.Where(c => c.UserId == CurrentUserId).ToListAsync();
                return View(model);
            }

            t.Type = model.Type;
            t.Amount = model.Amount;
            t.Date = model.Date;
            t.Notes = model.Notes;
            t.CategoryId = model.CategoryId;

            await db.SaveChangesAsync();
            TempData["ok"] = "Transaction updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var t = await db.Transactions.FirstOrDefaultAsync(x => x.Id == id && x.UserId == CurrentUserId);
            if (t is null) return NotFound();

            db.Transactions.Remove(t);
            await db.SaveChangesAsync();
            TempData["ok"] = "Transaction deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
