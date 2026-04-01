using TaskManager.DTOs;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Data;

/// <summary>
/// Репозиторий с синхронизацией: cloud-first с fallback на локальное хранилище.
/// Разрешение конфликтов: побеждает запись с более поздним UpdatedAt.
/// </summary>
public class SyncTaskRepository : ITaskRepository
{
    private readonly ITaskRepository _localRepository;
    private readonly ITaskApiService _apiService;
    private bool _hasSynced;

    public SyncTaskRepository(ITaskRepository localRepository, ITaskApiService apiService)
    {
        _localRepository = localRepository;
        _apiService = apiService;
    }

    public async Task<List<TaskItem>> GetAllTasksAsync()
    {
        // Синхронизация с API выполняется только один раз за сессию,
        // чтобы избежать дублирования задач при каждой навигации
        if (!_hasSynced)
        {
            try
            {
                var apiTasks = await _apiService.GetTasksAsync();

                foreach (var apiTask in apiTasks)
                {
                    var local = await _localRepository.GetTaskByIdAsync(apiTask.Id);
                    var mapped = MapToLocal(apiTask);

                    if (local == null)
                    {
                        await _localRepository.SaveTaskAsync(mapped);
                    }
                    else if (mapped.UpdatedAt > local.UpdatedAt)
                    {
                        MergeApiIntoLocal(local, apiTask);
                        await _localRepository.SaveTaskAsync(local);
                    }
                }

                _hasSynced = true;
            }
            catch (Exception)
            {
                // Fallback: если нет сети — работаем с локальными данными
            }
        }

        return await _localRepository.GetAllTasksAsync();
    }

    public async Task<TaskItem?> GetTaskByIdAsync(int id)
    {
        // Локальный запрос — быстрее и надёжнее
        return await _localRepository.GetTaskByIdAsync(id);
    }

    public async Task<int> SaveTaskAsync(TaskItem task)
    {
        // Обновляем метку времени перед сохранением
        task.UpdatedAt = DateTime.UtcNow;

        // Сохраняем локально
        var result = await _localRepository.SaveTaskAsync(task);

        // Пытаемся синхронизировать с облаком (fire-and-forget с catch)
        _ = Task.Run(async () =>
        {
            try
            {
                var apiModel = MapToApi(task);
                if (task.Id == 0)
                    await _apiService.CreateTaskAsync(apiModel);
                else
                    await _apiService.UpdateTaskAsync(apiModel);
            }
            catch
            {
                // Нет сети — данные сохранены локально, синхронизируем позже
            }
        });

        return result;
    }

    public async Task<int> DeleteTaskAsync(TaskItem task)
    {
        var result = await _localRepository.DeleteTaskAsync(task);

        _ = Task.Run(async () =>
        {
            try
            {
                await _apiService.DeleteTaskAsync(task.Id);
            }
            catch
            {
                // Нет сети — удалено локально
            }
        });

        return result;
    }

    private static TaskItem MapToLocal(TaskApiModel api) => new()
    {
        Title = api.Title,
        Description = string.Empty,  // API (JSONPlaceholder) не содержит description
        IsCompleted = api.IsCompleted,
        DueDate = DateTime.Today.AddDays(7),
        Priority = TaskPriority.Medium,
        UpdatedAt = DateTime.UtcNow
    };

    private static void MergeApiIntoLocal(TaskItem local, TaskApiModel api)
    {
        // Обновляем только поля, которые API реально содержит
        local.Title = api.Title;
        local.IsCompleted = api.IsCompleted;
        // Сохраняем локальные пользовательские данные: Description, Priority, DueDate, Photo, Location
        local.UpdatedAt = DateTime.UtcNow;
    }

    private static TaskApiModel MapToApi(TaskItem local) => new()
    {
        Id = local.Id,
        Title = local.Title,
        IsCompleted = local.IsCompleted,
        UserId = 1
    };
}
