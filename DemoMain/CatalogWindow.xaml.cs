using System.Windows;
using System.Windows.Controls;
using DemoMain.Models;
using DemoMain.Services;
using DemoMain.Statics;
using Microsoft.EntityFrameworkCore;

namespace DemoMain;

/// <summary>
/// Окно каталога товаров. Права на поиск, заказы и CRUD зависят от роли текущего пользователя.
/// </summary>
public partial class CatalogWindow : Window
{
    private List<Product> allProducts = new();
    private User? currentUser;
    private ProductEditWindow? productEditWindow;

    public Visibility AdvancedToolsVisibility { get; set; }
    public Visibility AdminButtonsVisibility { get; set; }
    public Visibility OrdersButtonVisibility { get; set; }

    public CatalogWindow(User user)
    {
        currentUser = user;
        ConfigureRights();
        InitializeComponent();
        DataContext = this;
        CurrentUserText.Text = "ФИО: " + user.FullName + " | роль: " + user.RoleName;
        LoadProducts();
    }

    public CatalogWindow()
    {
        currentUser = null;
        ConfigureRights();
        InitializeComponent();
        DataContext = this;
        CurrentUserText.Text = "ФИО: Гость | роль: гость";
        LoadProducts();
    }

    private void ConfigureRights()
    {
        var canUseAdvancedTools = currentUser?.IsAdmin == true || currentUser?.IsManager == true;
        AdvancedToolsVisibility = canUseAdvancedTools ? Visibility.Visible : Visibility.Collapsed;
        AdminButtonsVisibility = currentUser?.IsAdmin == true ? Visibility.Visible : Visibility.Collapsed;
        OrdersButtonVisibility = canUseAdvancedTools ? Visibility.Visible : Visibility.Collapsed;
    }

    private void LoadProducts()
    {
        try
        {
            using var db = new AppDbContext();
            allProducts = db.Products
                .Include(x => x.Category)
                .Include(x => x.Unit)
                .Include(x => x.Supplier)
                .Include(x => x.Manufacturer)
                .AsNoTracking()
                .ToList();

            FillCategoryBox();
            ApplyFilters();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить товары:\n" + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void FillCategoryBox()
    {
        CategoryBox.Items.Clear();
        CategoryBox.Items.Add("Все категории");

        foreach (var category in allProducts.Select(x => x.CategoryName).Where(x => x != "").Distinct().OrderBy(x => x))
        {
            CategoryBox.Items.Add(category);
        }

        CategoryBox.SelectedIndex = 0;
        SortBox.SelectedIndex = 0;
    }

    private void ApplyFilters()
    {
        var products = allProducts.AsEnumerable();

        // Гость и авторизованный клиент видят список без поиска, сортировки и фильтрации.
        if (AdvancedToolsVisibility == Visibility.Visible)
        {
            var search = SearchBox.Text.Trim().ToLower();
            if (search != "")
            {
                products = products.Where(x =>
                    x.Name.ToLower().Contains(search)
                    || x.Article.ToLower().Contains(search)
                    || x.SupplierName.ToLower().Contains(search));
            }

            if (CategoryBox.SelectedItem != null && CategoryBox.SelectedItem.ToString() != "Все категории")
            {
                products = products.Where(x => x.CategoryName == CategoryBox.SelectedItem.ToString());
            }

            products = SortBox.SelectedIndex switch
            {
                1 => products.OrderBy(x => x.Price),
                2 => products.OrderByDescending(x => x.Price),
                3 => products.OrderBy(x => x.DiscountPercent),
                4 => products.OrderByDescending(x => x.DiscountPercent),
                _ => products
            };
        }

        var result = products.ToList();
        ProductList.ItemsSource = result;
        CountText.Text = "Показано товаров: " + result.Count;
    }

    private void AddProductButton_Click(object sender, RoutedEventArgs e)
    {
        var product = new Product
        {
            Article = GetNextArticle(),
            Unit = new Unit { Name = "шт." },
            Photo = "Res/picture.png"
        };

        OpenProductWindow(product, true);
    }

    private void EditProductButton_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as Button)?.CommandParameter is not Product product)
        {
            return;
        }

        using var db = new AppDbContext();
        var editable = db.Products
            .Include(x => x.Category)
            .Include(x => x.Unit)
            .Include(x => x.Supplier)
            .Include(x => x.Manufacturer)
            .First(x => x.ProductId == product.ProductId);

        OpenProductWindow(editable, false);
    }

    private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if ((sender as Button)?.CommandParameter is not Product product)
            {
                return;
            }

            using var db = new AppDbContext();
            var editable = db.Products
                .Include(x => x.OrderItems)
                .First(x => x.ProductId == product.ProductId);

            if (editable.StockQuantity > 0)
            {
                MessageBox.Show("Нельзя удалить товар, пока он есть на складе.",
                    "Удаление запрещено", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (editable.OrderItems.Count > 0)
            {
                MessageBox.Show("Нельзя удалить товар, который уже используется в заказах.",
                    "Удаление запрещено", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var answer = MessageBox.Show("Удалить товар \"" + editable.Name + "\"?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (answer != MessageBoxResult.Yes)
            {
                return;
            }

            FileStorage.DeleteProductPhoto(editable.Photo);
            db.Products.Remove(editable);
            db.SaveChanges();
            LoadProducts();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось удалить товар:\n" + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void OpenProductWindow(Product product, bool isNewProduct)
    {
        if (productEditWindow != null)
        {
            productEditWindow.Activate();
            return;
        }

        try
        {
            productEditWindow = new ProductEditWindow(product, isNewProduct)
            {
                Owner = this
            };

            if (productEditWindow.ShowDialog() == true)
            {
                SaveProduct(product, isNewProduct);
                LoadProducts();
            }
        }
        finally
        {
            productEditWindow = null;
        }
    }

    private void SaveProduct(Product product, bool isNewProduct)
    {
        using var db = new AppDbContext();

        var target = isNewProduct
            ? new Product()
            : db.Products.First(x => x.ProductId == product.ProductId);

        target.Article = product.Article;
        target.Name = product.Name;
        target.Price = product.Price;
        target.DiscountPercent = product.DiscountPercent;
        target.StockQuantity = product.StockQuantity;
        target.Description = product.Description;
        target.Photo = product.Photo;
        target.Unit = GetOrCreateUnit(db, product.UnitName);
        target.Supplier = GetOrCreateSupplier(db, product.SupplierName);
        target.Manufacturer = GetOrCreateManufacturer(db, product.ManufacturerName);
        target.Category = GetOrCreateCategory(db, product.CategoryName);

        if (isNewProduct)
        {
            db.Products.Add(target);
        }

        db.SaveChanges();
    }

    private string GetNextArticle()
    {
        using var db = new AppDbContext();
        var number = db.Products.Count() + 1;
        return "NEW" + number.ToString("000");
    }

    private Unit GetOrCreateUnit(AppDbContext db, string name)
    {
        var unit = db.Units.FirstOrDefault(x => x.Name == name);
        if (unit != null) return unit;
        unit = new Unit { Name = name };
        db.Units.Add(unit);
        return unit;
    }

    private Supplier GetOrCreateSupplier(AppDbContext db, string name)
    {
        var supplier = db.Suppliers.FirstOrDefault(x => x.Name == name);
        if (supplier != null) return supplier;
        supplier = new Supplier { Name = name };
        db.Suppliers.Add(supplier);
        return supplier;
    }

    private Manufacturer GetOrCreateManufacturer(AppDbContext db, string name)
    {
        var manufacturer = db.Manufacturers.FirstOrDefault(x => x.Name == name);
        if (manufacturer != null) return manufacturer;
        manufacturer = new Manufacturer { Name = name };
        db.Manufacturers.Add(manufacturer);
        return manufacturer;
    }

    private Category GetOrCreateCategory(AppDbContext db, string name)
    {
        var category = db.Categories.FirstOrDefault(x => x.Name == name);
        if (category != null) return category;
        category = new Category { Name = name };
        db.Categories.Add(category);
        return category;
    }

    private void ImportButton_Click(object sender, RoutedEventArgs e)
    {
        var folder = ChooseImportFolder();
        if (folder == "")
        {
            return;
        }

        try
        {
            var result = new ImportDataService().ImportAll(folder);
            MessageBox.Show(result.ToMessage(), "Импорт", MessageBoxButton.OK, MessageBoxImage.Information);
            LoadProducts();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось выполнить импорт:\n" + ex.Message,
                "Импорт", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private string ChooseImportFolder()
    {
        return FileStorage.DefaultImportFolder;
    }

    private void OrdersButton_Click(object sender, RoutedEventArgs e)
    {
        new OrdersWindow(currentUser).Show();
        Close();
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        Session.CurrentUser = null;
        new MainWindow().Show();
        Close();
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
    private void CategoryBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
    private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
}
