namespace MyFinanceApp.Models;

public enum Category
{
    Salary,
    Food,
    Transport,
    Entertainment,
    Shopping,
    Other
}

public static class CategoryExtensions
{
    public static string ToRussianName(this Category category)
    {
        return category switch
        {
            Category.Salary => "Зарплата",
            Category.Food => "Еда",
            Category.Transport => "Транспорт",
            Category.Entertainment => "Развлечения",
            Category.Shopping => "Покупки",
            _ => "Прочее"
        };
    }
}
