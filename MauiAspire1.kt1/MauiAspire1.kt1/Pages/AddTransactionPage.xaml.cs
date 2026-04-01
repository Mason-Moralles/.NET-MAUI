using System.Globalization;
using MyFinanceApp.Models;
using MyFinanceApp.Services;

namespace MyFinanceApp.Pages;

public partial class AddTransactionPage : ContentPage, IQueryAttributable
{
    private readonly TransactionService transactionService;

    public AddTransactionPage(TransactionService transactionService)
    {
        InitializeComponent();
        this.transactionService = transactionService;
        CategoryPicker.ItemsSource = transactionService.Categories
            .Select(category => new CategoryOption(category, category.ToRussianName()))
            .ToList();
        CategoryPicker.SelectedIndex = 0;
        TransactionDatePicker.Date = DateTime.Today;
        BindingContext = this;
    }

    public string PageHint => IncomeSwitch?.IsToggled == true
        ? "Сохраните новый доход и он сразу появится на главной странице."
        : "Сохраните новый расход и он сразу уменьшит общий баланс.";

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("type", out var typeValue))
        {
            var type = Uri.UnescapeDataString(typeValue?.ToString() ?? string.Empty);
            IncomeSwitch.IsToggled = string.Equals(type, "income", StringComparison.OrdinalIgnoreCase);
            Title = IncomeSwitch.IsToggled ? "Новый доход" : "Новый расход";
            OnPropertyChanged(nameof(PageHint));
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(DescriptionEntry.Text))
        {
            await DisplayAlert("Ошибка", "Введите описание операции.", "ОК");
            return;
        }

        if (!decimal.TryParse(AmountEntry.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var amount) &&
            !decimal.TryParse(AmountEntry.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
        {
            await DisplayAlert("Ошибка", "Введите корректную сумму.", "ОК");
            return;
        }

        transactionService.AddTransaction(new Transaction
        {
            Description = DescriptionEntry.Text.Trim(),
            Amount = Math.Abs(amount),
            Date = TransactionDatePicker.Date,
            Category = (CategoryPicker.SelectedItem as CategoryOption)?.Value ?? Category.Other,
            IsIncome = IncomeSwitch.IsToggled
        });

        await Shell.Current.GoToAsync("..");
    }
}
