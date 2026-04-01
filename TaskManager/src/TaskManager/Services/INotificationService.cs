namespace TaskManager.Services;

/// <summary>
/// Сервис для отправки и планирования локальных уведомлений.
/// Платформенные реализации: Platforms/Android, Platforms/Windows.
/// </summary>
public interface INotificationService
{
    /// <summary>Показать уведомление немедленно.</summary>
    Task ShowInstantNotificationAsync(string title, string message);

    /// <summary>Запланировать уведомление на указанное время.</summary>
    Task ScheduleNotificationAsync(int id, string title, string message, DateTime scheduledTime);

    /// <summary>Отменить запланированное уведомление.</summary>
    Task CancelNotificationAsync(int id);
}
