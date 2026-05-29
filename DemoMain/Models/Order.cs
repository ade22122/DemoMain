using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace DemoMain.Models;

/// <summary>
/// Заказ клиента. Номер заказа из Excel используется как основной ключ.
/// Состав заказа хранится в OrderItems, чтобы не держать список товаров одной строкой.
/// </summary>
public class Order
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    public DateTime? OrderDate { get; set; }
    public DateTime? DeliveryDate { get; set; }

    public int PickupPointId { get; set; }
    public int? UserId { get; set; }
    public int OrderStatusId { get; set; }

    [Required, MaxLength(20)]
    public string ReceiveCode { get; set; } = "";

    [MaxLength(150)]
    public string CustomerNameSnapshot { get; set; } = "";

    public PickupPoint? PickupPoint { get; set; }
    public User? User { get; set; }
    public OrderStatus? OrderStatus { get; set; }
    public List<OrderItem> Items { get; set; } = new();

    [NotMapped]
    public string CustomerDisplay => User?.FullName ?? CustomerNameSnapshot;

    [NotMapped]
    public string PickupPointText => PickupPoint?.Address ?? "";

    [NotMapped]
    public string StatusText => OrderStatus?.Name ?? "";

    [NotMapped]
    public string OrderDateText => OrderDate?.ToString("dd.MM.yyyy") ?? "Дата не задана";

    [NotMapped]
    public string DeliveryDateText => DeliveryDate?.ToString("dd.MM.yyyy") ?? "Дата не задана";

    [NotMapped]
    public decimal TotalPrice => Items.Sum(i => i.LineTotal);

    [NotMapped]
    public string TotalText => TotalPrice.ToString("0.##", CultureInfo.CurrentCulture) + " руб.";

    [NotMapped]
    public string ItemsText => Items.Count == 0
        ? "Состав не заполнен"
        : string.Join("; ", Items.Select(i => i.Product?.Article + " x" + i.Quantity));
}
