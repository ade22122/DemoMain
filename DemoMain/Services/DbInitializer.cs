using DemoMain.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoMain.Services;

/// <summary>
/// Создает базу при первом запуске и добавляет минимальные справочники.
/// Полные данные загружаются через импорт Excel или SQL-скрипт.
/// </summary>
public static class DbInitializer
{
    public static void EnsureDatabase()
    {
        using var db = new AppDbContext();
        db.Database.EnsureCreated();
        EnsureDefaults(db);
    }

    public static void EnsureDefaults(AppDbContext db)
    {
        AddRole(db, "Администратор");
        AddRole(db, "Менеджер");
        AddRole(db, "Авторизированный клиент");

        AddStatus(db, "Новый");
        AddStatus(db, "Завершен");

        if (!db.Units.Any())
        {
            db.Units.Add(new Unit { Name = "шт." });
        }

        db.SaveChanges();
    }

    private static void AddRole(AppDbContext db, string name)
    {
        if (!db.Roles.Any(x => x.Name == name))
        {
            db.Roles.Add(new Role { Name = name });
        }
    }

    private static void AddStatus(AppDbContext db, string name)
    {
        if (!db.OrderStatuses.Any(x => x.Name == name))
        {
            db.OrderStatuses.Add(new OrderStatus { Name = name });
        }
    }
}
