using System.ComponentModel.DataAnnotations;

namespace DemoMain.Models;

/// <summary>
/// Единица измерения товара: штука, комплект и т.д.
/// </summary>
public class Unit
{
    public int UnitId { get; set; }

    [Required, MaxLength(30)]
    public string Name { get; set; } = "";

    public List<Product> Products { get; set; } = new();
}
