using System.ComponentModel.DataAnnotations.Schema;

namespace DemoMain.Models;

/// <summary>
/// Строка состава заказа: какой товар и в каком количестве заказан.
/// </summary>
public class OrderItem
{
    public int OrderItemId { get; set; }

    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }

    public Order? Order { get; set; }
    public Product? Product { get; set; }

    [NotMapped]
    public decimal LineTotal => (Product?.DiscountPrice ?? 0m) * Quantity;

    [NotMapped]
    public string ProductText => Product == null ? "" : Product.Article + " | " + Product.Name;
}
