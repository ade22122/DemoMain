using System.ComponentModel.DataAnnotations;

namespace DemoMain.Models;

/// <summary>
/// Категория книги. Хранится отдельно, чтобы название категории не дублировалось в товарах.
/// </summary>
public class Category
{
    public int CategoryId { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = "";

    public List<Product> Products { get; set; } = new();
}
