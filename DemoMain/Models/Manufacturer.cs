using System.ComponentModel.DataAnnotations;

namespace DemoMain.Models;

/// <summary>
/// Производитель/издательство книги из исходной Excel-таблицы.
/// </summary>
public class Manufacturer
{
    public int ManufacturerId { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = "";

    public List<Product> Products { get; set; } = new();
}
