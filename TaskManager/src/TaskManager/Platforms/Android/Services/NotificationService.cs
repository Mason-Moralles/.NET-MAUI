using global::Android.App;
using global::Android.Content;
using AndroidX.Core.App;
using TaskManager.Services;
using Application = global::Android.App.Application;

namespace TaskManager.Platforms.Android.Services;

/// <summary>
/// Android-реализация INotificationService через NotificationManagerCompat + AlarmManager.
/// Требует разрешений: VIBRATE, POST_NOTIFICATIONS (Android 13+).
/// </summary>
public class NotificationService : INotificationService
{
    private const string ChannelId = "task_reminders";
    private const string ChannelName = "Напоминания о задачах";

    public NotificationService()
    {
        EnsureChannelCreated();
    }

    private static void EnsureChannelCreated()
    {
        if (!OperatingSystem.IsAndroidVersionAtLeast(26)) return;

        var channel = new NotificationChannel(ChannelId, ChannelName, NotificationImportance.Default)
        {
            Description = "Уведомления о сроках задач"
        };
        var manager = (NotificationManager?)Application.Context.GetSystemService(Context.NotificationService);
        manager?.CreateNotificationChannel(channel);
    }

    public Task ShowInstantNotificationAsync(string title, string message)
    {
        var context = Application.Context;
        var notification = new NotificationCompat.Builder(context, ChannelId)
            .SetSmallIcon(global::Android.Resource.Drawable.IcDialogInfo)!
            .SetContentTitle(title)!
            .SetContentText(message)!
            .SetAutoCancel(true)!
            .SetPriority(NotificationCompat.PriorityDefault)!
            .Build();

        NotificationManagerCompat.From(context).Notify(Environment.TickCount, notification!);

        return Task.CompletedTask;
    }

    public Task ScheduleNotificationAsync(int id, string title, string message, DateTime scheduledTime)
    {
        var context = Application.Context;
        var alarmManager = (AlarmManager?)context.GetSystemService(Context.AlarmService);
        if (alarmManager == null)
        {
            // Fallback: показать немедленно
            return ShowInstantNotificationAsync(title, message);
        }

        var intent = new Intent(context, typeof(NotificationReceiver));
        intent.PutExtra("id", id);
        intent.PutExtra("title", title);
        intent.PutExtra("message", message);
        intent.PutExtra("channelId", ChannelId);

        var flags = PendingIntentFlags.UpdateCurrent;
        if (OperatingSystem.IsAndroidVersionAtLeast(23))
            flags |= PendingIntentFlags.Immutable;

        var pendingIntent = PendingIntent.GetBroadcast(context, id, intent, flags);
        if (pendingIntent == null)
            return ShowInstantNotificationAsync(title, message);

        // Время в миллисекундах с epoch (Java-формат)
        var triggerTime = new DateTimeOffset(scheduledTime).ToUnixTimeMilliseconds();
        if (triggerTime <= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())
        {
            // Время в прошлом — показать немедленно
            return ShowInstantNotificationAsync(title, message);
        }

        if (OperatingSystem.IsAndroidVersionAtLeast(23))
            alarmManager.SetExactAndAllowWhileIdle(AlarmType.RtcWakeup, triggerTime, pendingIntent);
        else
            alarmManager.SetExact(AlarmType.RtcWakeup, triggerTime, pendingIntent);
        return Task.CompletedTask;
    }

    public Task CancelNotificationAsync(int id)
    {
        var context = Application.Context;
        var intent = new Intent(context, typeof(NotificationReceiver));
        var flags = PendingIntentFlags.UpdateCurrent;
        if (OperatingSystem.IsAndroidVersionAtLeast(23))
            flags |= PendingIntentFlags.Immutable;

        var pendingIntent = PendingIntent.GetBroadcast(context, id, intent, flags);
        if (pendingIntent != null)
        {
            var alarmManager = (AlarmManager?)context.GetSystemService(Context.AlarmService);
            alarmManager?.Cancel(pendingIntent);
        }

        var notifManager = NotificationManagerCompat.From(context);
        notifManager!.Cancel(id);
        return Task.CompletedTask;
    }
}

/// <summary>
/// BroadcastReceiver для показа запланированного уведомления при срабатывании AlarmManager.
/// </summary>
[BroadcastReceiver(Enabled = true, Exported = false)]
public class NotificationReceiver : BroadcastReceiver
{
    public override void OnReceive(Context? context, Intent? intent)
    {
        if (context == null || intent == null) return;

        var id = intent.GetIntExtra("id", 0);
        var title = intent.GetStringExtra("title") ?? "Напоминание";
        var message = intent.GetStringExtra("message") ?? string.Empty;
        var channelId = intent.GetStringExtra("channelId") ?? "task_reminders";

        var builder = new NotificationCompat.Builder(context, channelId)
            .SetSmallIcon(global::Android.Resource.Drawable.IcDialogInfo)!
            .SetContentTitle(title)!
            .SetContentText(message)!
            .SetAutoCancel(true)!
            .SetPriority(NotificationCompat.PriorityDefault);

        var manager = NotificationManagerCompat.From(context);
        manager!.Notify(id, builder!.Build()!);
    }
}
