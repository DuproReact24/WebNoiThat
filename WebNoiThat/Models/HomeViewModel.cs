namespace WebNoiThat.Models;

public class HomeViewModel
{
    public IReadOnlyList<Product> Products { get; init; } = [];
    public IReadOnlyList<Category> Categories { get; init; } = [];
    public int? SelectedCategoryId { get; init; }
    public string? Search { get; init; }
}
