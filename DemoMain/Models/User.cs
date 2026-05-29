using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DemoMain.Models;

/// <summary>
/// Пользователь системы из таблицы импорта user_import.xlsx.
/// Пароль оставлен открытым, как в исходных данных задания.
/// </summary>
public class User
{
    public int UserId { get; set; }

    public int RoleId { get; set; }

    [Required, MaxLength(150)]
    public string FullName { get; set; } = "";

    [Required, MaxLength(100)]
    public string Login { get; set; } = "";

    [Required, MaxLength(100)]
    public string Password { get; set; } = "";

    public Role? Role { get; set; }

    public List<Order> Orders { get; set; } = new();

    [NotMapped]
    public string RoleName => Role?.Name ?? "";

    [NotMapped]
    public bool IsAdmin => RoleName.Equals("Администратор", StringComparison.OrdinalIgnoreCase);

    [NotMapped]
    public bool IsManager => RoleName.Equals("Менеджер", StringComparison.OrdinalIgnoreCase);

    [NotMapped]
    public bool IsClient => RoleName.Equals("Авторизированный клиент", StringComparison.OrdinalIgnoreCase);
}
