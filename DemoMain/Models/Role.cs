using System.ComponentModel.DataAnnotations;

namespace DemoMain.Models;

/// <summary>
/// Роль пользователя: клиент, менеджер или администратор.
/// Вынесена отдельно, чтобы таблица пользователей соответствовала 3НФ.
/// </summary>
public class Role
{
    public int RoleId { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = "";

    public List<User> Users { get; set; } = new();
}
