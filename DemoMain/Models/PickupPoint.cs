using System.ComponentModel.DataAnnotations;

namespace DemoMain.Models;

/// <summary>
/// Пункт выдачи заказа. Номер строки из Excel сохраняется как ключ, потому что заказы ссылаются на него.
/// </summary>
public class PickupPoint
{
    public int PickupPointId { get; set; }

    [Required, MaxLength(250)]
    public string Address { get; set; } = "";

    public List<Order> Orders { get; set; } = new();
}
