using Microsoft.EntityFrameworkCore;
using WebNoiThat.Models;

namespace WebNoiThat.Data;

public static class StoreSeeder
{
    public static async Task InitializeAsync(StoreDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (await db.Categories.AnyAsync()) return;

        var living = new Category { Name = "Phòng khách" };
        var bedroom = new Category { Name = "Phòng ngủ" };
        var dining = new Category { Name = "Phòng ăn" };
        var decor = new Category { Name = "Đồ trang trí" };
        db.Categories.AddRange(living, bedroom, dining, decor);
        await db.SaveChangesAsync();

        db.Products.AddRange(
            new Product { Name = "Sofa Mây", Subtitle = "Sofa phòng khách · Vải linen", Price = 18_900_000m, ImageUrl = "https://images.unsplash.com/photo-1555041469-a586c61ea9bc?auto=format&fit=crop&w=900&q=80", CategoryId = living.Id },
            new Product { Name = "Bàn trà An", Subtitle = "Bàn trà · Gỗ sồi tự nhiên", Price = 6_500_000m, ImageUrl = "https://images.unsplash.com/photo-1533090481720-856c6e3c1fdc?auto=format&fit=crop&w=900&q=80", CategoryId = living.Id },
            new Product { Name = "Giường Nhiên", Subtitle = "Giường ngủ · Gỗ ash", Price = 22_400_000m, ImageUrl = "https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?auto=format&fit=crop&w=900&q=80", CategoryId = bedroom.Id },
            new Product { Name = "Ghế thư giãn Lặng", Subtitle = "Ghế thư giãn · Gỗ tần bì", Price = 9_800_000m, ImageUrl = "https://images.unsplash.com/photo-1618221195710-dd6b41faaea6?auto=format&fit=crop&w=900&q=80", CategoryId = living.Id }
        );
        await db.SaveChangesAsync();
    }
}
