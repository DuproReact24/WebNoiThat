using System.ComponentModel.DataAnnotations;

namespace WebNoiThat.Models;

public class Product
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Name { get; set; } = "";

    [StringLength(300)]
    public string? Subtitle { get; set; }

    [StringLength(2000)]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0", "999999999999")]
    public decimal Price { get; set; }

    [Required, StringLength(1000)]
    public string ImageUrl { get; set; } = "";

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
