using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebNoiThat.Data;
using WebNoiThat.Models;

namespace WebNoiThat.Controllers;

public class AdminController(StoreDbContext db, IConfiguration configuration) : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
    {
        var expectedUser = configuration["Admin:Username"] ?? "admin";
        var expectedPassword = configuration["Admin:Password"] ?? "";
        var suppliedPassword = Encoding.UTF8.GetBytes(password ?? "");
        var expectedPasswordBytes = Encoding.UTF8.GetBytes(expectedPassword);
        var validPassword = suppliedPassword.Length == expectedPasswordBytes.Length &&
            CryptographicOperations.FixedTimeEquals(suppliedPassword, expectedPasswordBytes);

        if (!string.Equals(username, expectedUser, StringComparison.Ordinal) || !validPassword)
        {
            ViewBag.Error = "Tên đăng nhập hoặc mật khẩu chưa đúng.";
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, expectedUser), new Claim(ClaimTypes.Role, "Admin")],
            CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl!) : RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index()
    {
        var products = db.Products.AsNoTracking();
        var model = new AdminDashboardViewModel
        {
            ProductCount = await products.CountAsync(),
            ActiveProductCount = await products.CountAsync(p => p.IsActive),
            HiddenProductCount = await products.CountAsync(p => !p.IsActive),
            CategoryCount = await db.Categories.CountAsync(),
            RecentProducts = await products.Include(p => p.Category)
                .OrderByDescending(p => p.UpdatedAt).Take(5).ToListAsync()
        };
        return View(model);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Products(string? search, int? categoryId, string? status)
    {
        var query = db.Products.AsNoTracking().Include(p => p.Category).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search) || (p.Subtitle != null && p.Subtitle.Contains(search)));
        if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId.Value);
        if (status == "active") query = query.Where(p => p.IsActive);
        if (status == "hidden") query = query.Where(p => !p.IsActive);

        ViewBag.Categories = await db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.Status = status;
        return View(await query.OrderByDescending(p => p.UpdatedAt).ToListAsync());
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadCategories();
        return View("ProductForm", new Product { IsActive = true });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product)
    {
        product.Category = null;
        if (!await db.Categories.AnyAsync(c => c.Id == product.CategoryId))
            ModelState.AddModelError(nameof(product.CategoryId), "Vui lòng chọn danh mục hợp lệ.");
        if (!ModelState.IsValid)
        {
            await LoadCategories();
            return View("ProductForm", product);
        }

        product.CreatedAt = product.UpdatedAt = DateTime.UtcNow;
        db.Products.Add(product);
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã thêm sản phẩm.";
        return RedirectToAction(nameof(Products));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound();
        await LoadCategories();
        return View("ProductForm", product);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Product input)
    {
        if (id != input.Id) return BadRequest();
        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound();
        input.Category = null;
        if (!await db.Categories.AnyAsync(c => c.Id == input.CategoryId))
            ModelState.AddModelError(nameof(input.CategoryId), "Vui lòng chọn danh mục hợp lệ.");
        if (!ModelState.IsValid)
        {
            await LoadCategories();
            return View("ProductForm", input);
        }

        product.Name = input.Name;
        product.Subtitle = input.Subtitle;
        product.Description = input.Description;
        product.Price = input.Price;
        product.ImageUrl = input.ImageUrl;
        product.CategoryId = input.CategoryId;
        product.IsActive = input.IsActive;
        product.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật sản phẩm.";
        return RedirectToAction(nameof(Products));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is not null)
        {
            db.Products.Remove(product);
            await db.SaveChangesAsync();
            TempData["Success"] = "Đã xóa sản phẩm.";
        }
        return RedirectToAction(nameof(Products));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Categories()
    {
        return View(await db.Categories.AsNoTracking().Include(c => c.Products).OrderBy(c => c.Name).ToListAsync());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(string name)
    {
        name = (name ?? "").Trim();
        if (name.Length is 0 or > 80)
            TempData["Error"] = "Tên danh mục cần có từ 1 đến 80 ký tự.";
        else if (await db.Categories.AnyAsync(c => c.Name == name))
            TempData["Error"] = "Danh mục này đã tồn tại.";
        else
        {
            db.Categories.Add(new Category { Name = name });
            await db.SaveChangesAsync();
            TempData["Success"] = "Đã thêm danh mục.";
        }
        return RedirectToAction(nameof(Categories));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await db.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);
        if (category is null) return RedirectToAction(nameof(Categories));
        if (category.Products.Count > 0)
            TempData["Error"] = "Danh mục đang có sản phẩm. Hãy chuyển hoặc xóa sản phẩm trước.";
        else
        {
            db.Categories.Remove(category);
            await db.SaveChangesAsync();
            TempData["Success"] = "Đã xóa danh mục.";
        }
        return RedirectToAction(nameof(Categories));
    }

    private async Task LoadCategories() =>
        ViewBag.Categories = await db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
}
