using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartExpenseWeb.Data;
using SmartExpenseWeb.Models;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Linq;

namespace SmartExpenseWeb.Controllers
{
    [Authorize]
    public class CategoriesController : Controller
    {
        private readonly AppDbContext _db;

        public CategoriesController(AppDbContext db)
        {
            _db = db;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET: /Categories
        public async Task<IActionResult> Index()
        {
            var items = await _db.Categories
                .Where(c => c.UserId == CurrentUserId)
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(items);
        }

        // GET: /Categories/Create
        [HttpGet]
        public IActionResult Create() => View(new Category());

        // POST: /Categories/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category model)
        {
            if (!ModelState.IsValid) return View(model);

            model.UserId = CurrentUserId;
            _db.Categories.Add(model);
            await _db.SaveChangesAsync();

            TempData["ok"] = "Category created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Categories/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _db.Categories
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == CurrentUserId);

            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /Categories/Edit
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Category model)
        {
            if (!ModelState.IsValid) return View(model);

            var item = await _db.Categories
                .FirstOrDefaultAsync(x => x.Id == model.Id && x.UserId == CurrentUserId);

            if (item == null) return NotFound();

            item.Name = model.Name;
            await _db.SaveChangesAsync();

            TempData["ok"] = "Category updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Categories/Delete
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.Categories
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == CurrentUserId);

            if (item == null) return NotFound();

            _db.Categories.Remove(item);
            await _db.SaveChangesAsync();

            TempData["ok"] = "Category deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
