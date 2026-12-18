namespace WebNoiThat.Models;

public class AdminDashboardViewModel
{
    public int ProductCount { get; init; }
    public int ActiveProductCount { get; init; }
    public int HiddenProductCount { get; init; }
    public int CategoryCount { get; init; }
    public IReadOnlyList<Product> RecentProducts { get; init; } = [];
}
