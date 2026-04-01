using System.Collections.ObjectModel;
using System.Globalization;
using MyFinanceApp.Models;
using MyFinanceApp.Services;

namespace MyFinanceApp.Pages;

public partial class CategoriesPage : ContentPage
{
    private readonly TransactionService transactionService;

    public CategoriesPage(TransactionService transactionService)
    {
        InitializeComponent();
        this.transactionService = transactionService;
        Categories = new ObservableCollection<CategoryItem>();
        BindingContext = this;
    }

    public ObservableCollection<CategoryItem> Categories { get; }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Categories.Clear();
        foreach (var category in Enum.GetValues<Category>())
        {
            Categories.Add(new CategoryItem(
                category.ToRussianName(),
                $"Операций: {transactionService.CountByCategory(category)}",
                transactionService.SumByCategory(category).ToString("N0", CultureInfo.GetCultureInfo("ru-RU")) + " ₽"));
        }
    }

    public sealed record CategoryItem(string Name, string CountText, string TotalText);
}
