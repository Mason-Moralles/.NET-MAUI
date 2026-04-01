using SQLite;
using TaskManager.Models;

namespace TaskManager.Data;

public class SQLiteTaskRepository : ITaskRepository
{
    private SQLiteAsyncConnection? _database;

    private async Task<SQLiteAsyncConnection> GetDatabaseAsync()
    {
        if (_database is not null)
            return _database;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "tasks.db");
        _database = new SQLiteAsyncConnection(dbPath);
        await _database.CreateTableAsync<TaskItem>();

        // Миграция: добавляем колонки, появившиеся в КТ-5/КТ-6
        await MigrateAsync(_database);

        // Seed sample data if empty
        var count = await _database.Table<TaskItem>().CountAsync();
        if (count == 0)
        {
            await SeedDataAsync(_database);
        }

        return _database;
    }

    /// <summary>
    /// Добавляет недостающие колонки для обратной совместимости со старыми БД.
    /// sqlite-net CreateTableAsync не добавляет колонки к существующим таблицам.
    /// </summary>
    private static async Task MigrateAsync(SQLiteAsyncConnection db)
    {
        var columns = await db.QueryScalarsAsync<string>(
            "SELECT name FROM pragma_table_info('TaskItem')");

        if (!columns.Contains("UpdatedAt"))
            await db.ExecuteAsync("ALTER TABLE TaskItem ADD COLUMN UpdatedAt TEXT NOT NULL DEFAULT '2000-01-01'");

        if (!columns.Contains("PhotoPath"))
            await db.ExecuteAsync("ALTER TABLE TaskItem ADD COLUMN PhotoPath TEXT");

        if (!columns.Contains("LocationName"))
            await db.ExecuteAsync("ALTER TABLE TaskItem ADD COLUMN LocationName TEXT");
    }

    private static async Task SeedDataAsync(SQLiteAsyncConnection db)
    {
        var sampleTasks = new List<TaskItem>
        {
            new() { Title = "Изучить MVVM паттерн", Description = "Разобраться с INotifyPropertyChanged, ICommand и привязками данных", DueDate = DateTime.Today.AddDays(2), Priority = TaskPriority.High },
            new() { Title = "Настроить SQLite", Description = "Подключить sqlite-net-pcl и создать репозиторий", DueDate = DateTime.Today.AddDays(5), Priority = TaskPriority.Medium },
            new() { Title = "Реализовать API клиент", Description = "Создать HttpClient сервис для работы с REST API", DueDate = DateTime.Today.AddDays(7), Priority = TaskPriority.Medium },
            new() { Title = "Купить продукты", Description = "Молоко, хлеб, яйца, сыр", DueDate = DateTime.Today, Priority = TaskPriority.Low },
            new() { Title = "Подготовить презентацию", Description = "Слайды для защиты проекта", DueDate = DateTime.Today.AddDays(-1), Priority = TaskPriority.High },
            new() { Title = "Прочитать документацию MAUI", Description = "Microsoft Learn: Navigation в MAUI", DueDate = DateTime.Today.AddDays(3), IsCompleted = true, Priority = TaskPriority.Low },
            new() { Title = "Написать unit-тесты", Description = "Покрыть тестами ViewModel и Repository", DueDate = DateTime.Today.AddDays(10), Priority = TaskPriority.Medium },
        };

        foreach (var task in sampleTasks)
        {
            await db.InsertAsync(task);
        }
    }

    public async Task<List<TaskItem>> GetAllTasksAsync()
    {
        var db = await GetDatabaseAsync();
        return await db.Table<TaskItem>().ToListAsync();
    }

    public async Task<TaskItem?> GetTaskByIdAsync(int id)
    {
        var db = await GetDatabaseAsync();
        return await db.Table<TaskItem>().Where(t => t.Id == id).FirstOrDefaultAsync();
    }

    public async Task<int> SaveTaskAsync(TaskItem task)
    {
        var db = await GetDatabaseAsync();
        if (task.Id != 0)
        {
            return await db.UpdateAsync(task);
        }
        else
        {
            return await db.InsertAsync(task);
        }
    }

    public async Task<int> DeleteTaskAsync(TaskItem task)
    {
        var db = await GetDatabaseAsync();
        return await db.DeleteAsync(task);
    }
}
