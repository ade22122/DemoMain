using System.Windows;
using System.Windows.Controls;
using DemoMain.Models;
using DemoMain.Services;
using Microsoft.EntityFrameworkCore;

namespace DemoMain;

/// <summary>
/// Окно просмотра заказов. Менеджер работает в режиме просмотра, администратор получает CRUD.
/// </summary>
public partial class OrdersWindow : Window
{
    private readonly User? currentUser;
    private List<Order> allOrders = new();
    private OrderEditWindow? editWindow;

    public Visibility AdminButtonsVisibility { get; set; }

    public OrdersWindow(User? user)
    {
        currentUser = user;
        AdminButtonsVisibility = currentUser?.IsAdmin == true ? Visibility.Visible : Visibility.Collapsed;

        InitializeComponent();
        DataContext = this;
        CurrentUserText.Text = currentUser == null
            ? "ФИО: Гость"
            : "ФИО: " + currentUser.FullName + " | роль: " + currentUser.RoleName;
        LoadOrders();
    }

    private void LoadOrders()
    {
        try
        {
            using var db = new AppDbContext();
            allOrders = db.Orders
                .Include(x => x.User)
                .Include(x => x.PickupPoint)
                .Include(x => x.OrderStatus)
                .Include(x => x.Items)
                .ThenInclude(x => x.Product)
                .AsNoTracking()
                .ToList();

            FillStatusBox();
            ApplyFilters();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить заказы:\n" + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void FillStatusBox()
    {
        StatusBox.Items.Clear();
        StatusBox.Items.Add("Все статусы");

        foreach (var status in allOrders.Select(x => x.StatusText).Where(x => x != "").Distinct().OrderBy(x => x))
        {
            StatusBox.Items.Add(status);
        }

        StatusBox.SelectedIndex = 0;
        SortBox.SelectedIndex = 0;
    }

    private void ApplyFilters()
    {
        var orders = allOrders.AsEnumerable();
        var search = SearchBox.Text.Trim().ToLower();

        if (search != "")
        {
            orders = orders.Where(x =>
                x.OrderId.ToString().Contains(search)
                || x.CustomerDisplay.ToLower().Contains(search)
                || x.ReceiveCode.ToLower().Contains(search)
                || x.ItemsText.ToLower().Contains(search));
        }

        if (StatusBox.SelectedItem != null && StatusBox.SelectedItem.ToString() != "Все статусы")
        {
            orders = orders.Where(x => x.StatusText == StatusBox.SelectedItem.ToString());
        }

        orders = SortBox.SelectedIndex switch
        {
            1 => orders.OrderBy(x => x.OrderDate),
            2 => orders.OrderByDescending(x => x.OrderDate),
            3 => orders.OrderBy(x => x.TotalPrice),
            4 => orders.OrderByDescending(x => x.TotalPrice),
            _ => orders
        };

        var result = orders.ToList();
        OrdersGrid.ItemsSource = result;
        CountText.Text = "Показано заказов: " + result.Count;
    }

    private void AddOrderButton_Click(object sender, RoutedEventArgs e)
    {
        var order = new Order
        {
            OrderId = GetNextOrderId(),
            OrderDate = DateTime.Today,
            DeliveryDate = DateTime.Today.AddDays(3),
            ReceiveCode = GetNextReceiveCode()
        };

        OpenOrderWindow(order, true);
    }

    private void EditOrderButton_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as Button)?.CommandParameter is not Order order)
        {
            return;
        }

        using var db = new AppDbContext();
        var editable = db.Orders
            .Include(x => x.User)
            .Include(x => x.PickupPoint)
            .Include(x => x.OrderStatus)
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .First(x => x.OrderId == order.OrderId);

        OpenOrderWindow(editable, false);
    }

    private void DeleteOrderButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if ((sender as Button)?.CommandParameter is not Order order)
            {
                return;
            }

            var answer = MessageBox.Show("Удалить заказ №" + order.OrderId + "?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (answer != MessageBoxResult.Yes)
            {
                return;
            }

            using var db = new AppDbContext();
            var editable = db.Orders.Include(x => x.Items).First(x => x.OrderId == order.OrderId);
            db.Orders.Remove(editable);
            db.SaveChanges();
            LoadOrders();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось удалить заказ:\n" + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void OpenOrderWindow(Order order, bool isNewOrder)
    {
        if (editWindow != null)
        {
            editWindow.Activate();
            return;
        }

        try
        {
            editWindow = new OrderEditWindow(order, isNewOrder)
            {
                Owner = this
            };

            if (editWindow.ShowDialog() == true)
            {
                SaveOrder(order, isNewOrder);
                LoadOrders();
            }
        }
        finally
        {
            editWindow = null;
        }
    }

    private void SaveOrder(Order order, bool isNewOrder)
    {
        using var db = new AppDbContext();

        var target = isNewOrder
            ? new Order { OrderId = order.OrderId }
            : db.Orders.Include(x => x.Items).First(x => x.OrderId == order.OrderId);

        db.OrderItems.RemoveRange(target.Items);
        target.Items.Clear();

        target.OrderDate = order.OrderDate;
        target.DeliveryDate = order.DeliveryDate;
        target.PickupPointId = order.PickupPointId;
        target.UserId = order.UserId;
        target.CustomerNameSnapshot = order.CustomerNameSnapshot;
        target.ReceiveCode = order.ReceiveCode;
        target.OrderStatusId = order.OrderStatusId;

        foreach (var item in order.Items)
        {
            target.Items.Add(new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity
            });
        }

        if (isNewOrder)
        {
            db.Orders.Add(target);
        }

        db.SaveChanges();
    }

    private int GetNextOrderId()
    {
        using var db = new AppDbContext();
        return db.Orders.Select(x => x.OrderId).DefaultIfEmpty(0).Max() + 1;
    }

    private string GetNextReceiveCode()
    {
        using var db = new AppDbContext();
        var max = db.Orders
            .Select(x => x.ReceiveCode)
            .AsEnumerable()
            .Select(x => int.TryParse(x, out var number) ? number : 900)
            .DefaultIfEmpty(900)
            .Max();

        return (max + 1).ToString();
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        if (currentUser == null)
        {
            new CatalogWindow().Show();
        }
        else
        {
            new CatalogWindow(currentUser).Show();
        }

        Close();
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
    private void StatusBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
    private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
}
