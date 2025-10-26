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
    public class DashboardController(AppDbContext db) : Controller
    {
        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public async Task<IActionResult> Index(int? month, int? year)
        {
            var now = DateTime.UtcNow;
            int m = month ?? now.Month;
            int y = year ?? now.Year;

            var items = await db.Transactions
                .Include(t => t.Category)
                .Where(t => t.UserId == CurrentUserId && t.Date.Month == m && t.Date.Year == y)
                .OrderByDescending(t => t.Date)
                .ToListAsync();

            var vm = new DashboardViewModel
            {
                Income = items.Where(i => i.Type == TransactionType.Income).Sum(i => i.Amount),
                Expense = items.Where(i => i.Type == TransactionType.Expense).Sum(i => i.Amount),
                Recent = items.Take(10).ToList(),
                TopExpenses = items
                    .Where(i => i.Type == TransactionType.Expense)
                    .GroupBy(i => i.Category.Name)
                    .Select(g => (Category: g.Key, Amount: g.Sum(x => x.Amount)))
                    .OrderByDescending(x => x.Amount)
                    .Take(5)
                    .ToList()
            };

            ViewBag.Month = m;
            ViewBag.Year = y;
            return View(vm);
        }
    }
}
