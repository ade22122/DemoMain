using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using DemoMain.Models;
using DemoMain.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;

namespace DemoMain;

/// <summary>
/// Окно добавления и редактирования товара.
/// Оно валидирует ввод, выбирает изображение и возвращает заполненную модель в каталог.
/// </summary>
public partial class ProductEditWindow : Window
{
    private readonly Product product;
    private readonly bool isNewProduct;
    private readonly string oldPhoto;
    private string selectedPhoto = "";

    public ProductEditWindow(Product product, bool isNewProduct)
    {
        InitializeComponent();
        this.product = product;
        this.isNewProduct = isNewProduct;
        oldPhoto = product.Photo;

        TitleText.Text = isNewProduct ? "Добавление товара" : "Редактирование товара";
        Title = TitleText.Text;

        LoadDictionaries();
        FillForm();
    }

    private void LoadDictionaries()
    {
        using var db = new AppDbContext();

        CategoryBox.ItemsSource = db.Categories.AsNoTracking().OrderBy(x => x.Name).Select(x => x.Name).ToList();
        UnitBox.ItemsSource = db.Units.AsNoTracking().OrderBy(x => x.Name).Select(x => x.Name).ToList();
        SupplierBox.ItemsSource = db.Suppliers.AsNoTracking().OrderBy(x => x.Name).Select(x => x.Name).ToList();
        ManufacturerBox.ItemsSource = db.Manufacturers.AsNoTracking().OrderBy(x => x.Name).Select(x => x.Name).ToList();
    }

    private void FillForm()
    {
        ArticleBox.Text = product.Article;
        NameBox.Text = product.Name;
        CategoryBox.Text = product.CategoryName;
        UnitBox.Text = string.IsNullOrWhiteSpace(product.UnitName) ? "шт." : product.UnitName;
        PriceBox.Text = product.Price.ToString("0.##", CultureInfo.CurrentCulture);
        DiscountBox.Text = product.DiscountPercent.ToString();
        StockBox.Text = product.StockQuantity.ToString();
        SupplierBox.Text = product.SupplierName;
        ManufacturerBox.Text = product.ManufacturerName;
        DescriptionBox.Text = product.Description;
        PhotoText.Text = product.Photo;
        ShowPhoto(product.Photo);
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!CheckForm())
            {
                return;
            }

            product.Article = ArticleBox.Text.Trim();
            product.Name = NameBox.Text.Trim();
            product.Category = new Category { Name = CategoryBox.Text.Trim() };
            product.Unit = new Unit { Name = UnitBox.Text.Trim() };
            product.Price = ParseDecimal(PriceBox.Text.Trim());
            product.DiscountPercent = int.Parse(DiscountBox.Text.Trim());
            product.StockQuantity = int.Parse(StockBox.Text.Trim());
            product.Supplier = new Supplier { Name = SupplierBox.Text.Trim() };
            product.Manufacturer = new Manufacturer { Name = ManufacturerBox.Text.Trim() };
            product.Description = DescriptionBox.Text.Trim();

            if (selectedPhoto != "")
            {
                product.Photo = FileStorage.SaveProductPhoto(selectedPhoto, product.Article);
                FileStorage.DeleteProductPhoto(oldPhoto);
            }
            else if (string.IsNullOrWhiteSpace(product.Photo))
            {
                product.Photo = "Res/picture.png";
            }

            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось сохранить товар:\n" + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private bool CheckForm()
    {
        if (ArticleBox.Text.Trim() == "" || NameBox.Text.Trim() == "" || CategoryBox.Text.Trim() == "")
        {
            MessageBox.Show("Заполните артикул, название и категорию.",
                "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (UnitBox.Text.Trim() == "" || SupplierBox.Text.Trim() == "" || ManufacturerBox.Text.Trim() == "")
        {
            MessageBox.Show("Заполните единицу измерения, поставщика и производителя.",
                "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        var price = ParseDecimal(PriceBox.Text.Trim());
        if (price <= 0)
        {
            MessageBox.Show("Цена должна быть числом больше 0.",
                "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (!int.TryParse(DiscountBox.Text, out var discount) || discount < 0 || discount > 99)
        {
            MessageBox.Show("Скидка должна быть числом от 0 до 99.",
                "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (!int.TryParse(StockBox.Text, out var stock) || stock < 0)
        {
            MessageBox.Show("Количество на складе должно быть числом 0 или больше.",
                "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        return true;
    }

    private void ChoosePhotoButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "Картинки|*.jpg;*.jpeg;*.png"
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        var file = new FileInfo(dialog.FileName);
        if (file.Length > FileStorage.MaxPhotoSize)
        {
            MessageBox.Show("Фото слишком большое. Максимум 2 МБ.",
                "Фото", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        selectedPhoto = dialog.FileName;
        PhotoText.Text = selectedPhoto;
        ShowPhoto(selectedPhoto);
    }

    private void ShowPhoto(string photo)
    {
        try
        {
            var path = File.Exists(photo) ? photo : FileStorage.ResolvePhotoPath(photo);
            PhotoImage.Source = new BitmapImage(new Uri(path, UriKind.RelativeOrAbsolute));
        }
        catch
        {
            PhotoImage.Source = new BitmapImage(new Uri(FileStorage.ResolvePhotoPath("Res/picture.png"), UriKind.Absolute));
        }
    }

    private void NumberBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !e.Text.All(char.IsDigit);
    }

    private void NumberBox_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        var text = e.DataObject.GetData(typeof(string)) as string ?? "";
        if (!text.All(char.IsDigit))
        {
            e.CancelCommand();
        }
    }

    private void DecimalBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !e.Text.All(ch => char.IsDigit(ch) || ch == ',' || ch == '.');
    }

    private void DecimalBox_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        var text = e.DataObject.GetData(typeof(string)) as string ?? "";
        if (!text.All(ch => char.IsDigit(ch) || ch == ',' || ch == '.'))
        {
            e.CancelCommand();
        }
    }

    private static decimal ParseDecimal(string value)
    {
        // Пользователь может ввести цену с точкой или запятой, поэтому пробуем оба варианта.
        if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.CurrentCulture, out var number))
        {
            return number;
        }

        decimal.TryParse(value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out number);
        return number;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
