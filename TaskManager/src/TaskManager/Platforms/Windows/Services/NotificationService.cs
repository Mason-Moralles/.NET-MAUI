using Windows.Data.Xml.Dom;
using Windows.UI.Notifications;
using TaskManager.Services;

namespace TaskManager.Platforms.Windows.Services;

/// <summary>
/// Windows-реализация INotificationService через WinRT ToastNotificationManager.
/// Работает в packaged-приложениях (MSIX). Для unpackaged требует регистрации AUMID.
/// </summary>
public class NotificationService : INotificationService
{
    private const string AppId = "com.companyname.taskmanager";

    public Task ShowInstantNotificationAsync(string title, string message)
    {
        try
        {
            var toastXml = BuildToastXml(title, message);
            var toast = new ToastNotification(toastXml);
            ToastNotificationManager.CreateToastNotifier(AppId).Show(toast);
        }
        catch
        {
            // В unpackaged-режиме (WindowsPackageType=None) toast требует регистрации.
            // Ошибка игнорируется — уведомления доступны после упаковки в MSIX.
        }
        return Task.CompletedTask;
    }

    public Task ScheduleNotificationAsync(int id, string title, string message, DateTime scheduledTime)
    {
        try
        {
            var deliverAt = scheduledTime > DateTime.Now
                ? scheduledTime
                : DateTime.Now.AddSeconds(5);

            var toastXml = BuildToastXml(title, message);
            var scheduled = new ScheduledToastNotification(toastXml, new DateTimeOffset(deliverAt))
            {
                Id = id.ToString()
            };
            ToastNotificationManager.CreateToastNotifier(AppId).AddToSchedule(scheduled);
        }
        catch { }
        return Task.CompletedTask;
    }

    public Task CancelNotificationAsync(int id)
    {
        try
        {
            var notifier = ToastNotificationManager.CreateToastNotifier(AppId);
            var scheduled = notifier.GetScheduledToastNotifications()
                .FirstOrDefault(n => n.Id == id.ToString());
            if (scheduled != null)
                notifier.RemoveFromSchedule(scheduled);
        }
        catch { }
        return Task.CompletedTask;
    }

    private static XmlDocument BuildToastXml(string title, string message)
    {
        var toastXml = ToastNotificationManager.GetTemplateContent(ToastTemplateType.ToastText02);
        var textNodes = toastXml.GetElementsByTagName("text");
        textNodes[0].AppendChild(toastXml.CreateTextNode(title));
        textNodes[1].AppendChild(toastXml.CreateTextNode(message));
        return toastXml;
    }
}
