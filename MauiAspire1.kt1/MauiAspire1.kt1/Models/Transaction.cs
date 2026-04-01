namespace MyFinanceApp.Models;

public sealed class Transaction
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTime Date { get; set; } = DateTime.Today;

    public Category Category { get; set; }

    public bool IsIncome { get; set; }

    public string CategoryName => Category.ToRussianName();

    public string CategoryIcon => Category switch
    {
        Category.Salary => "💰",
        Category.Food => "🍔",
        Category.Transport => "🚗",
        Category.Entertainment => "🎮",
        Category.Shopping => "🛒",
        _ => "📦"
    };

    public string SignedAmount => $"{(IsIncome ? "+" : "-")}{Amount:N0} ₽";
}
