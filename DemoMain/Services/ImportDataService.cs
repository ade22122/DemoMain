using System.Globalization;
using System.IO;
using ClosedXML.Excel;
using DemoMain.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoMain.Services;

/// <summary>
/// Загружает Excel-файлы из папки import в нормализованную базу данных.
/// Все методы сделаны идемпотентными: повторный импорт обновляет записи, а не плодит дубли.
/// </summary>
public class ImportDataService
{
    private readonly CultureInfo ruCulture = CultureInfo.GetCultureInfo("ru-RU");

    public ImportResult ImportAll(string importFolder)
    {
        if (!Directory.Exists(importFolder))
        {
            throw new DirectoryNotFoundException("Папка импорта не найдена: " + importFolder);
        }

        using var db = new AppDbContext();
        DbInitializer.EnsureDefaults(db);
        using var transaction = db.Database.BeginTransaction();

        var result = new ImportResult();
        FileStorage.CopyImportImages(importFolder);

        ImportUsers(db, Path.Combine(importFolder, "user_import.xlsx"), result);
        ImportPickupPoints(db, Path.Combine(importFolder, "Пункты выдачи_import.xlsx"), result);
        ImportProducts(db, Path.Combine(importFolder, "Tovar.xlsx"), importFolder, result);
        ImportOrders(db, Path.Combine(importFolder, "Заказ_import.xlsx"), result);

        db.SaveChanges();
        transaction.Commit();

        return result;
    }

    private void ImportUsers(AppDbContext db, string path, ImportResult result)
    {
        if (!File.Exists(path))
        {
            result.Warnings.Add("Не найден файл пользователей: " + Path.GetFileName(path));
            return;
        }

        using var workbook = new XLWorkbook(path);
        var sheet = workbook.Worksheets.First();

        var lastRow = sheet.LastRowUsed()?.RowNumber() ?? 0;
        for (var row = 2; row <= lastRow; row++)
        {
            var roleName = Text(sheet.Cell(row, 1));
            var fullName = Text(sheet.Cell(row, 2));
            var login = Text(sheet.Cell(row, 3));
            var password = Text(sheet.Cell(row, 4));

            if (string.IsNullOrWhiteSpace(login))
            {
                continue;
            }

            var role = GetOrCreateRole(db, roleName);
            var user = db.Users.Include(x => x.Role).FirstOrDefault(x => x.Login == login);
            if (user == null)
            {
                user = new User { Login = login };
                db.Users.Add(user);
            }

            user.Role = role;
            user.FullName = fullName;
            user.Password = password;
            result.Users++;
        }

        db.SaveChanges();
    }

    private void ImportPickupPoints(AppDbContext db, string path, ImportResult result)
    {
        if (!File.Exists(path))
        {
            result.Warnings.Add("Не найден файл пунктов выдачи: " + Path.GetFileName(path));
            return;
        }

        using var workbook = new XLWorkbook(path);
        var sheet = workbook.Worksheets.First();

        var lastRow = sheet.LastRowUsed()?.RowNumber() ?? 0;
        for (var row = 1; row <= lastRow; row++)
        {
            var address = Text(sheet.Cell(row, 1));
            if (string.IsNullOrWhiteSpace(address))
            {
                continue;
            }

            var point = db.PickupPoints.FirstOrDefault(x => x.PickupPointId == row);
            if (point == null)
            {
                point = new PickupPoint { PickupPointId = row };
                db.PickupPoints.Add(point);
            }

            point.Address = address;
            result.PickupPoints++;
        }

        db.SaveChanges();
    }

    private void ImportProducts(AppDbContext db, string path, string importFolder, ImportResult result)
    {
        if (!File.Exists(path))
        {
            result.Warnings.Add("Не найден файл товаров: " + Path.GetFileName(path));
            return;
        }

        using var workbook = new XLWorkbook(path);
        var sheet = workbook.Worksheets.First();

        var lastRow = sheet.LastRowUsed()?.RowNumber() ?? 0;
        for (var row = 2; row <= lastRow; row++)
        {
            var article = Text(sheet.Cell(row, 1));
            if (string.IsNullOrWhiteSpace(article))
            {
                continue;
            }

            var product = db.Products.FirstOrDefault(x => x.Article == article);
            if (product == null)
            {
                product = new Product { Article = article };
                db.Products.Add(product);
            }

            product.Name = Text(sheet.Cell(row, 2));
            product.Unit = GetOrCreateUnit(db, Text(sheet.Cell(row, 3)));
            product.Price = DecimalValue(sheet.Cell(row, 4));
            product.Supplier = GetOrCreateSupplier(db, Text(sheet.Cell(row, 5)));
            product.Manufacturer = GetOrCreateManufacturer(db, Text(sheet.Cell(row, 6)));
            product.Category = GetOrCreateCategory(db, Text(sheet.Cell(row, 7)));
            product.DiscountPercent = IntValue(sheet.Cell(row, 8));
            product.StockQuantity = IntValue(sheet.Cell(row, 9));
            product.Description = Text(sheet.Cell(row, 10));
            product.Photo = FileStorage.SaveImportedPhoto(importFolder, Text(sheet.Cell(row, 11)));
            result.Products++;
        }

        db.SaveChanges();
    }

    private void ImportOrders(AppDbContext db, string path, ImportResult result)
    {
        if (!File.Exists(path))
        {
            result.Warnings.Add("Не найден файл заказов: " + Path.GetFileName(path));
            return;
        }

        using var workbook = new XLWorkbook(path);
        var sheet = workbook.Worksheets.First();

        var lastRow = sheet.LastRowUsed()?.RowNumber() ?? 0;
        for (var row = 2; row <= lastRow; row++)
        {
            var orderId = IntValue(sheet.Cell(row, 1));
            if (orderId <= 0)
            {
                continue;
            }

            var order = db.Orders
                .Include(x => x.Items)
                .FirstOrDefault(x => x.OrderId == orderId);

            if (order == null)
            {
                order = new Order { OrderId = orderId };
                db.Orders.Add(order);
            }
            else
            {
                db.OrderItems.RemoveRange(order.Items);
                order.Items.Clear();
            }

            order.OrderDate = DateValue(sheet.Cell(row, 3), result, "Дата заказа", orderId);
            order.DeliveryDate = DateValue(sheet.Cell(row, 4), result, "Дата доставки", orderId);
            order.PickupPointId = IntValue(sheet.Cell(row, 5));
            order.CustomerNameSnapshot = Text(sheet.Cell(row, 6));
            order.User = db.Users.FirstOrDefault(x => x.FullName == order.CustomerNameSnapshot);
            order.ReceiveCode = Text(sheet.Cell(row, 7));
            order.OrderStatus = GetOrCreateStatus(db, Text(sheet.Cell(row, 8)));

            foreach (var item in ParseOrderItems(Text(sheet.Cell(row, 2)), result, orderId))
            {
                var product = db.Products.FirstOrDefault(x => x.Article == item.article);
                if (product == null)
                {
                    result.Warnings.Add($"Заказ {orderId}: товар {item.article} не найден в базе.");
                    continue;
                }

                order.Items.Add(new OrderItem
                {
                    Product = product,
                    Quantity = item.quantity
                });
                result.OrderItems++;
            }

            result.Orders++;
        }

        db.SaveChanges();
    }

    private IEnumerable<(string article, int quantity)> ParseOrderItems(string value, ImportResult result, int orderId)
    {
        var parts = value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        for (var index = 0; index + 1 < parts.Length; index += 2)
        {
            if (!int.TryParse(parts[index + 1], out var quantity) || quantity <= 0)
            {
                result.Warnings.Add($"Заказ {orderId}: некорректное количество для товара {parts[index]}.");
                continue;
            }

            yield return (parts[index], quantity);
        }
    }

    private Role GetOrCreateRole(AppDbContext db, string name)
    {
        name = Normalize(name);
        var role = db.Roles.FirstOrDefault(x => x.Name == name);
        if (role != null)
        {
            return role;
        }

        role = new Role { Name = name };
        db.Roles.Add(role);
        db.SaveChanges();
        return role;
    }

    private OrderStatus GetOrCreateStatus(AppDbContext db, string name)
    {
        name = Normalize(name);
        var status = db.OrderStatuses.FirstOrDefault(x => x.Name == name);
        if (status != null)
        {
            return status;
        }

        status = new OrderStatus { Name = name };
        db.OrderStatuses.Add(status);
        db.SaveChanges();
        return status;
    }

    private Unit GetOrCreateUnit(AppDbContext db, string name)
    {
        name = Normalize(name);
        var unit = db.Units.FirstOrDefault(x => x.Name == name);
        if (unit != null)
        {
            return unit;
        }

        unit = new Unit { Name = name };
        db.Units.Add(unit);
        db.SaveChanges();
        return unit;
    }

    private Supplier GetOrCreateSupplier(AppDbContext db, string name)
    {
        name = Normalize(name);
        var supplier = db.Suppliers.FirstOrDefault(x => x.Name == name);
        if (supplier != null)
        {
            return supplier;
        }

        supplier = new Supplier { Name = name };
        db.Suppliers.Add(supplier);
        db.SaveChanges();
        return supplier;
    }

    private Manufacturer GetOrCreateManufacturer(AppDbContext db, string name)
    {
        name = Normalize(name);
        var manufacturer = db.Manufacturers.FirstOrDefault(x => x.Name == name);
        if (manufacturer != null)
        {
            return manufacturer;
        }

        manufacturer = new Manufacturer { Name = name };
        db.Manufacturers.Add(manufacturer);
        db.SaveChanges();
        return manufacturer;
    }

    private Category GetOrCreateCategory(AppDbContext db, string name)
    {
        name = Normalize(name);
        var category = db.Categories.FirstOrDefault(x => x.Name == name);
        if (category != null)
        {
            return category;
        }

        category = new Category { Name = name };
        db.Categories.Add(category);
        db.SaveChanges();
        return category;
    }

    private DateTime? DateValue(IXLCell cell, ImportResult result, string fieldName, int orderId)
    {
        if (cell.TryGetValue<DateTime>(out var date))
        {
            return date;
        }

        var text = Text(cell);
        if (DateTime.TryParse(text, ruCulture, DateTimeStyles.None, out date))
        {
            return date;
        }

        if (!string.IsNullOrWhiteSpace(text))
        {
            result.Warnings.Add($"Заказ {orderId}: поле \"{fieldName}\" содержит некорректную дату \"{text}\".");
        }

        return null;
    }

    private static int IntValue(IXLCell cell)
    {
        if (cell.TryGetValue<int>(out var number))
        {
            return number;
        }

        int.TryParse(Text(cell), out number);
        return number;
    }

    private static decimal DecimalValue(IXLCell cell)
    {
        if (cell.TryGetValue<decimal>(out var number))
        {
            return number;
        }

        decimal.TryParse(Text(cell), NumberStyles.Any, CultureInfo.CurrentCulture, out number);
        return number;
    }

    private static string Text(IXLCell cell)
    {
        return (cell.GetFormattedString() ?? "").Trim();
    }

    private static string Normalize(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? "Не указано" : value.Trim();
    }
}
