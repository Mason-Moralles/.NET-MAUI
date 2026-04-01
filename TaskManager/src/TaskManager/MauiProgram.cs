using Microsoft.Extensions.Logging;
using Polly;
using TaskManager.Data;
using TaskManager.Services;
using TaskManager.ViewModels;
using TaskManager.Views;

namespace TaskManager;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // ── Данные ──────────────────────────────────────────────────────────────
        builder.Services.AddSingleton<SQLiteTaskRepository>();

        // КТ-5: HTTP-клиент с Polly retry (3 попытки, экспоненциальная задержка)
        builder.Services.AddHttpClient<ITaskApiService, TaskApiService>()
            .AddTransientHttpErrorPolicy(p =>
                p.WaitAndRetryAsync(3, retryAttempt =>
                    TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))));

        // КТ-5: SyncTaskRepository — cloud-first + local fallback + conflict resolution
        builder.Services.AddSingleton<ITaskRepository>(sp =>
            new SyncTaskRepository(
                sp.GetRequiredService<SQLiteTaskRepository>(),
                sp.GetRequiredService<ITaskApiService>()));

        // ── Сервисы ─────────────────────────────────────────────────────────────
        builder.Services.AddSingleton<CsvExportService>();

        // КТ-6: Кроссплатформенные сервисы (MediaPicker, Geolocation)
        builder.Services.AddSingleton<ICameraService, CameraService>();
        builder.Services.AddSingleton<ILocationService, LocationService>();

        // КТ-6: Платформенно-специфичные сервисы
#if ANDROID
        builder.Services.AddSingleton<INotificationService,
            TaskManager.Platforms.Android.Services.NotificationService>();
        builder.Services.AddSingleton<IBiometricService,
            TaskManager.Platforms.Android.Services.BiometricService>();
#elif WINDOWS
        builder.Services.AddSingleton<INotificationService,
            TaskManager.Platforms.Windows.Services.NotificationService>();
        builder.Services.AddSingleton<IBiometricService,
            TaskManager.Platforms.Windows.Services.BiometricService>();
#endif

        // ── ViewModels ──────────────────────────────────────────────────────────
        builder.Services.AddSingleton<TaskListViewModel>();
        builder.Services.AddTransient<TaskDetailViewModel>();

        // ── Pages ───────────────────────────────────────────────────────────────
        builder.Services.AddSingleton<TaskListPage>();
        builder.Services.AddTransient<TaskDetailPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
