using System.Net.Http.Json;
using System.Text.Json;
using TaskManager.DTOs;

namespace TaskManager.Services;

public class TaskApiService : ITaskApiService
{
    private readonly HttpClient _httpClient;

    public TaskApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");
        _httpClient.Timeout = TimeSpan.FromSeconds(30);
    }

    public async Task<List<TaskApiModel>> GetTasksAsync()
    {
        var response = await _httpClient.GetAsync("todos?_limit=20");
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<TaskApiModel>>(content) ?? [];
    }

    public async Task<TaskApiModel?> GetTaskByIdAsync(int id)
    {
        var response = await _httpClient.GetAsync($"todos/{id}");
        if (!response.IsSuccessStatusCode) return null;

        return await response.Content.ReadFromJsonAsync<TaskApiModel>();
    }

    public async Task<TaskApiModel?> CreateTaskAsync(TaskApiModel task)
    {
        var response = await _httpClient.PostAsJsonAsync("todos", task);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TaskApiModel>();
    }

    public async Task<bool> UpdateTaskAsync(TaskApiModel task)
    {
        var response = await _httpClient.PutAsJsonAsync($"todos/{task.Id}", task);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"todos/{id}");
        return response.IsSuccessStatusCode;
    }
}
