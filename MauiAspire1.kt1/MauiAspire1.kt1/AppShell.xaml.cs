namespace MyFinanceApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(Pages.AddTransactionPage), typeof(Pages.AddTransactionPage));
    }
}
