namespace DemoMain.Services;

/// <summary>
/// Краткий отчет об импорте Excel-данных.
/// </summary>
public class ImportResult
{
    public int Users { get; set; }
    public int Products { get; set; }
    public int PickupPoints { get; set; }
    public int Orders { get; set; }
    public int OrderItems { get; set; }
    public List<string> Warnings { get; } = new();

    public string ToMessage()
    {
        var message = $"Импорт завершен.\nПользователи: {Users}\nТовары: {Products}\nПункты выдачи: {PickupPoints}\nЗаказы: {Orders}\nСтроки заказов: {OrderItems}";
        if (Warnings.Count > 0)
        {
            message += "\n\nПредупреждения:\n" + string.Join("\n", Warnings.Take(8));
        }

        return message;
    }
}
