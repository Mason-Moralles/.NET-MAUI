namespace MyFinanceApp.Models;

public sealed class CategoryOption
{
    public CategoryOption(Category value, string displayName)
    {
        Value = value;
        DisplayName = displayName;
    }

    public Category Value { get; }

    public string DisplayName { get; }
}