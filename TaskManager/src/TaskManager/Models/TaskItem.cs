using SQLite;

namespace TaskManager.Models;

public class TaskItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime DueDate { get; set; } = DateTime.Today.AddDays(7);
    public bool IsCompleted { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    // КТ-5: метка времени для разрешения конфликтов
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // КТ-6: платформенные данные
    public string? PhotoPath { get; set; }
    public string? LocationName { get; set; }

    // Вычисляемые свойства (не хранятся в БД)
    [Ignore]
    public string PriorityDisplay => Priority switch
    {
        TaskPriority.Low => "🟢 Низкий",
        TaskPriority.Medium => "🟡 Средний",
        TaskPriority.High => "🔴 Высокий",
        _ => "⚪ Неизвестно"
    };

    [Ignore]
    public Color PriorityColor => Priority switch
    {
        TaskPriority.Low => Colors.Green,
        TaskPriority.Medium => Colors.Orange,
        TaskPriority.High => Colors.Red,
        _ => Colors.Gray
    };

    [Ignore]
    public string StatusIcon => IsCompleted ? "✅" : "⬜";

    [Ignore]
    public string FormattedDate => DueDate.ToString("dd.MM.yyyy");

    [Ignore]
    public bool IsOverdue => !IsCompleted && DueDate < DateTime.Today;
}

public enum TaskPriority
{
    Low = 0,
    Medium = 1,
    High = 2
}
