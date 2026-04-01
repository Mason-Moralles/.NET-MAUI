using TaskManager.DTOs;

namespace TaskManager.Services;

public interface ITaskApiService
{
    Task<List<TaskApiModel>> GetTasksAsync();
    Task<TaskApiModel?> GetTaskByIdAsync(int id);
    Task<TaskApiModel?> CreateTaskAsync(TaskApiModel task);
    Task<bool> UpdateTaskAsync(TaskApiModel task);
    Task<bool> DeleteTaskAsync(int id);
}
