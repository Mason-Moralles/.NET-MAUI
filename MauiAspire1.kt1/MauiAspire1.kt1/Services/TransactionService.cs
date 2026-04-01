using System.Collections.ObjectModel;
using MyFinanceApp.Models;

namespace MyFinanceApp.Services;

public sealed class TransactionService
{
    public ObservableCollection<Transaction> Transactions { get; } =
    [
        new()
        {
            Description = "Зарплата за месяц",
            Amount = 65000,
            Date = DateTime.Today.AddDays(-8),
            Category = Category.Salary,
            IsIncome = true
        },
        new()
        {
            Description = "Покупка продуктов",
            Amount = 4200,
            Date = DateTime.Today.AddDays(-3),
            Category = Category.Food,
            IsIncome = false
        },
        new()
        {
            Description = "Такси до офиса",
            Amount = 760,
            Date = DateTime.Today.AddDays(-2),
            Category = Category.Transport,
            IsIncome = false
        },
        new()
        {
            Description = "Подписка на кинотеатр",
            Amount = 999,
            Date = DateTime.Today.AddDays(-1),
            Category = Category.Entertainment,
            IsIncome = false
        },
        new()
        {
            Description = "Возврат за покупку",
            Amount = 1800,
            Date = DateTime.Today,
            Category = Category.Shopping,
            IsIncome = true
        },
        new()
        {
            Description = "Канцтовары",
            Amount = 1200,
            Date = DateTime.Today,
            Category = Category.Other,
            IsIncome = false
        }
    ];

    public decimal TotalIncome => Transactions.Where(item => item.IsIncome).Sum(item => item.Amount);

    public decimal TotalExpense => Transactions.Where(item => !item.IsIncome).Sum(item => item.Amount);

    public decimal Balance => TotalIncome - TotalExpense;

    public double SavingsProgress => TotalIncome <= 0 ? 0 : Math.Clamp((double)(Balance / TotalIncome), 0, 1);

    public IReadOnlyList<Category> Categories => Enum.GetValues<Category>();

    public void AddTransaction(Transaction transaction)
    {
        Transactions.Insert(0, transaction);
    }

    public int CountByCategory(Category category)
    {
        return Transactions.Count(item => item.Category == category);
    }

    public decimal SumByCategory(Category category)
    {
        return Transactions.Where(item => item.Category == category).Sum(item => item.Amount);
    }
}
