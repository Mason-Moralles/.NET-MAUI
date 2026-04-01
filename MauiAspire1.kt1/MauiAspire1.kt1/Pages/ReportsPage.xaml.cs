using System.Collections.ObjectModel;
using System.Globalization;
using MyFinanceApp.Models;
using MyFinanceApp.Services;

namespace MyFinanceApp.Pages;

public partial class ReportsPage : ContentPage
{
    private readonly TransactionService transactionService;

    public ReportsPage(TransactionService transactionService)
    {
        InitializeComponent();
        this.transactionService = transactionService;
        CategorySummaries = new ObservableCollection<CategorySummary>();
        BindingContext = this;
    }

    public ObservableCollection<CategorySummary> CategorySummaries { get; }

    public string TotalIncomeText => transactionService.TotalIncome.ToString("N0", CultureInfo.GetCultureInfo("ru-RU")) + " ₽";

    public string TotalExpenseText => transactionService.TotalExpense.ToString("N0", CultureInfo.GetCultureInfo("ru-RU")) + " ₽";

    public string BalanceText => transactionService.Balance.ToString("N0", CultureInfo.GetCultureInfo("ru-RU")) + " ₽";

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CategorySummaries.Clear();
        foreach (var category in Enum.GetValues<Category>())
        {
            var total = transactionService.SumByCategory(category);
            CategorySummaries.Add(new CategorySummary(category.ToRussianName(), total.ToString("N0", CultureInfo.GetCultureInfo("ru-RU")) + " ₽"));
        }

        OnPropertyChanged(nameof(TotalIncomeText));
        OnPropertyChanged(nameof(TotalExpenseText));
        OnPropertyChanged(nameof(BalanceText));
    }

    public sealed record CategorySummary(string CategoryName, string TotalText);
}
