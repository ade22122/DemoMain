using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using DemoMain.Models;
using DemoMain.Services;
using Microsoft.EntityFrameworkCore;

namespace DemoMain;

/// <summary>
/// Форма добавления и редактирования заказа.
/// Строки заказа хранятся в ObservableCollection, чтобы DataGrid сразу видел изменения.
/// </summary>
public partial class OrderEditWindow : Window
{
    private readonly Order order;
    private readonly bool isNewOrder;
    private readonly ObservableCollection<OrderItem> items = new();
    private List<Product> products = new();

    public OrderEditWindow(Order order, bool isNewOrder)
    {
        InitializeComponent();
        this.order = order;
        this.isNewOrder = isNewOrder;

        TitleText.Text = isNewOrder ? "Добавление заказа" : "Редактирование заказа";
        Title = TitleText.Text;

        LoadDictionaries();
        FillForm();
    }

    private void LoadDictionaries()
    {
        using var db = new AppDbContext();

        var clients = db.Users
            .Include(x => x.Role)
            .AsNoTracking()
            .Where(x => x.Role != null && x.Role.Name == "Авторизированный клиент")
            .OrderBy(x => x.FullName)
            .ToList();

        UserBox.ItemsSource = clients;
        PickupPointBox.ItemsSource = db.PickupPoints.AsNoTracking().OrderBy(x => x.PickupPointId).ToList();
        StatusBox.ItemsSource = db.OrderStatuses.AsNoTracking().OrderBy(x => x.Name).ToList();

        products = db.Products
            .Include(x => x.Category)
            .Include(x => x.Unit)
            .Include(x => x.Supplier)
            .Include(x => x.Manufacturer)
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToList();

        ProductBox.ItemsSource = products;
    }

    private void FillForm()
    {
        OrderIdBox.Text = order.OrderId.ToString();
        ReceiveCodeBox.Text = order.ReceiveCode;
        OrderDatePicker.SelectedDate = order.OrderDate;
        DeliveryDatePicker.SelectedDate = order.DeliveryDate;
        UserBox.SelectedValue = order.UserId;
        PickupPointBox.SelectedValue = order.PickupPointId;
        StatusBox.SelectedValue = order.OrderStatusId;

        foreach (var item in order.Items)
        {
            var product = products.FirstOrDefault(x => x.ProductId == item.ProductId) ?? item.Product;
            if (product == null)
            {
                continue;
            }

            items.Add(new OrderItem
            {
                ProductId = product.ProductId,
                Product = product,
                Quantity = item.Quantity
            });
        }

        ItemsGrid.ItemsSource = items;
        QuantityBox.Text = "1";
    }

    private void AddItemButton_Click(object sender, RoutedEventArgs e)
    {
        if (ProductBox.SelectedItem is not Product product)
        {
            MessageBox.Show("Выберите товар.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!int.TryParse(QuantityBox.Text, out var quantity) || quantity <= 0)
        {
            MessageBox.Show("Количество должно быть числом больше 0.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var existing = items.FirstOrDefault(x => x.ProductId == product.ProductId);
        if (existing == null)
        {
            items.Add(new OrderItem
            {
                ProductId = product.ProductId,
                Product = product,
                Quantity = quantity
            });
        }
        else
        {
            existing.Quantity = quantity;
            ItemsGrid.Items.Refresh();
        }
    }

    private void RemoveItemButton_Click(object sender, RoutedEventArgs e)
    {
        if (ItemsGrid.SelectedItem is OrderItem item)
        {
            items.Remove(item);
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (!CheckForm())
        {
            return;
        }

        order.ReceiveCode = ReceiveCodeBox.Text.Trim();
        order.OrderDate = OrderDatePicker.SelectedDate;
        order.DeliveryDate = DeliveryDatePicker.SelectedDate;
        order.UserId = (int?)UserBox.SelectedValue;
        order.PickupPointId = (int)(PickupPointBox.SelectedValue ?? 0);
        order.OrderStatusId = (int)(StatusBox.SelectedValue ?? 0);
        order.CustomerNameSnapshot = (UserBox.SelectedItem as User)?.FullName ?? "";
        order.Items = items.ToList();

        DialogResult = true;
        Close();
    }

    private bool CheckForm()
    {
        if (ReceiveCodeBox.Text.Trim() == "")
        {
            MessageBox.Show("Введите код получения.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (OrderDatePicker.SelectedDate == null || DeliveryDatePicker.SelectedDate == null)
        {
            MessageBox.Show("Выберите даты заказа и доставки.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (DeliveryDatePicker.SelectedDate < OrderDatePicker.SelectedDate)
        {
            MessageBox.Show("Дата доставки не может быть раньше даты заказа.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (UserBox.SelectedItem == null || PickupPointBox.SelectedItem == null || StatusBox.SelectedItem == null)
        {
            MessageBox.Show("Выберите клиента, пункт выдачи и статус.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (items.Count == 0)
        {
            MessageBox.Show("Добавьте хотя бы один товар в заказ.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        return true;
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

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
