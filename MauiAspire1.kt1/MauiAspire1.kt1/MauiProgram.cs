using MyFinanceApp.Services;

namespace MyFinanceApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>();

        builder.Services.AddSingleton<TransactionService>();
        builder.Services.AddSingleton<MainPage>();
        builder.Services.AddSingleton<Pages.CategoriesPage>();
        builder.Services.AddSingleton<Pages.ReportsPage>();
        builder.Services.AddTransient<Pages.AddTransactionPage>();
        builder.Services.AddSingleton<AppShell>();

        return builder.Build();
    }
}
