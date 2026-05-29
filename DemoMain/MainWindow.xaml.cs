using System.Windows;
using DemoMain.Services;
using DemoMain.Statics;
using Microsoft.EntityFrameworkCore;

namespace DemoMain;

/// <summary>
/// Главное окно авторизации. Пользователь может войти по логину/паролю или открыть каталог как гость.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        try
        {
            // При первом запуске создаем пустую БД и обязательные справочники.
            DbInitializer.EnsureDatabase();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось подготовить базу данных:\n" + ex.Message,
                "База данных", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var login = LoginBox.Text.Trim();
            var password = PasswordBox.Password.Trim();

            if (login == "" || password == "")
            {
                MessageBox.Show("Введите логин и пароль.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new AppDbContext();
            var user = db.Users
                .Include(x => x.Role)
                .FirstOrDefault(x => x.Login == login && x.Password == password);

            if (user == null)
            {
                MessageBox.Show("Пользователь с таким логином и паролем не найден.",
                    "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Session.CurrentUser = user;
            new CatalogWindow(user).Show();
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось выполнить вход:\n" + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void GuestButton_Click(object sender, RoutedEventArgs e)
    {
        Session.CurrentUser = null;
        new CatalogWindow().Show();
        Close();
    }
}
