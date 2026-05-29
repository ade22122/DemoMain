using DemoMain.Models;

namespace DemoMain.Statics;

/// <summary>
/// Хранит пользователя, который сейчас работает в программе.
/// Null означает гостевой режим.
/// </summary>
public static class Session
{
    public static User? CurrentUser { get; set; }
}
