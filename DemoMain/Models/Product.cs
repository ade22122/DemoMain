using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using DemoMain.Services;

namespace DemoMain.Models;

/// <summary>
/// Товар магазина. Справочные поля вынесены во внешние таблицы, поэтому модель остается в 3НФ.
/// Свойства с [NotMapped] нужны только для удобного отображения в интерфейсе.
/// </summary>
public class Product
{
    public int ProductId { get; set; }

    [Required, MaxLength(30)]
    public string Article { get; set; } = "";

    [Required, MaxLength(250)]
    public string Name { get; set; } = "";

    public int UnitId { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    public int SupplierId { get; set; }
    public int ManufacturerId { get; set; }
    public int CategoryId { get; set; }

    public int DiscountPercent { get; set; }
    public int StockQuantity { get; set; }

    [MaxLength(1000)]
    public string Description { get; set; } = "";

    [MaxLength(260)]
    public string Photo { get; set; } = "Res/picture.png";

    public Unit? Unit { get; set; }
    public Supplier? Supplier { get; set; }
    public Manufacturer? Manufacturer { get; set; }
    public Category? Category { get; set; }

    public List<OrderItem> OrderItems { get; set; } = new();

    [NotMapped]
    public decimal DiscountPrice => Price - Price * DiscountPercent / 100m;

    [NotMapped]
    public string PriceText => Price.ToString("0.##", CultureInfo.CurrentCulture) + " руб.";

    [NotMapped]
    public string DiscountPriceText => DiscountPrice.ToString("0.##", CultureInfo.CurrentCulture) + " руб.";

    [NotMapped]
    public string DiscountText => DiscountPercent > 0 ? "Скидка " + DiscountPercent + "%" : "";

    [NotMapped]
    public string StockText => StockQuantity <= 0 ? "Нет на складе" : "На складе: " + StockQuantity;

    [NotMapped]
    public string CategoryName => Category?.Name ?? "";

    [NotMapped]
    public string UnitName => Unit?.Name ?? "";

    [NotMapped]
    public string SupplierName => Supplier?.Name ?? "";

    [NotMapped]
    public string ManufacturerName => Manufacturer?.Name ?? "";

    [NotMapped]
    public string PhotoPath => FileStorage.ResolvePhotoPath(Photo);

    [NotMapped]
    public Visibility DiscountVisibility => DiscountPercent > 0 ? Visibility.Visible : Visibility.Collapsed;

    [NotMapped]
    public TextDecorationCollection PriceDecoration =>
        DiscountPercent > 0 ? TextDecorations.Strikethrough : new TextDecorationCollection();

    [NotMapped]
    public System.Windows.Media.Brush CardBackground
    {
        get
        {
            // По заданию скидка больше 25% выделяется цветом #23E1EF.
            if (DiscountPercent > 25)
            {
                return new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#23E1EF"));
            }

            // Отсутствующие на складе товары делаем серыми, как в WpfApp2.
            return StockQuantity <= 0 ? System.Windows.Media.Brushes.LightGray : System.Windows.Media.Brushes.White;
        }
    }
}
