using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebNoiThat.Data;
using WebNoiThat.Models;

namespace WebNoiThat.Controllers;

public class HomeController(StoreDbContext db) : Controller
{
    public async Task<IActionResult> Index(int? categoryId, string? search)
    {
        var query = db.Products.AsNoTracking().Include(p => p.Category).Where(p => p.IsActive);
        if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId.Value);
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(p => p.Name.Contains(search));

        var model = new HomeViewModel
        {
            Products = await query.OrderByDescending(p => p.UpdatedAt).ToListAsync(),
            Categories = await db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync(),
            SelectedCategoryId = categoryId,
            Search = search
        };
        return View(model);
    }
}
