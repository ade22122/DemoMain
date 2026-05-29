using System.ComponentModel.DataAnnotations;

namespace DemoMain.Models;

/// <summary>
/// Статус заказа вынесен в справочник для нормализации.
/// </summary>
public class OrderStatus
{
    public int OrderStatusId { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = "";

    public List<Order> Orders { get; set; } = new();
}
