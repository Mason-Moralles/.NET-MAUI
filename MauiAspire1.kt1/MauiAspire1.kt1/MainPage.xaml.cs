using System.Collections.ObjectModel;
using System.Globalization;
using MyFinanceApp.Models;
using MyFinanceApp.Services;

namespace MyFinanceApp;

public partial class MainPage : ContentPage
{
    private readonly TransactionService transactionService;

    public MainPage(TransactionService transactionService)
    {
        InitializeComponent();
        this.transactionService = transactionService;
        Transactions = transactionService.Transactions;
        BindingContext = this;
    }

    public ObservableCollection<Transaction> Transactions { get; }

    public string BalanceText => transactionService.Balance.ToString("N0", CultureInfo.GetCultureInfo("ru-RU")) + " ₽";

    public double SavingsProgress => transactionService.SavingsProgress;

    public string ProgressText => $"Накоплено {SavingsProgress:P0} от всех поступлений";

    protected override void OnAppearing()
    {
        base.OnAppearing();
        OnPropertyChanged(nameof(BalanceText));
        OnPropertyChanged(nameof(SavingsProgress));
        OnPropertyChanged(nameof(ProgressText));
    }

    private async void OnIncomeClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"{nameof(Pages.AddTransactionPage)}?type=income");
    }

    private async void OnExpenseClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"{nameof(Pages.AddTransactionPage)}?type=expense");
    }

    private async void OnReportsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//reports");
    }
}
