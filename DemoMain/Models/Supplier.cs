using System.ComponentModel.DataAnnotations;

namespace DemoMain.Models;

/// <summary>
/// Поставщик из исходной таблицы. В данных задания здесь указаны авторы книг.
/// </summary>
public class Supplier
{
    public int SupplierId { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = "";

    public List<Product> Products { get; set; } = new();
}
