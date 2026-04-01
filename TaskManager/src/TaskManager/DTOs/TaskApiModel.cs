using System.Text.Json.Serialization;

namespace TaskManager.DTOs;

public class TaskApiModel
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("completed")]
    public bool IsCompleted { get; set; }

    [JsonPropertyName("userId")]
    public int UserId { get; set; } = 1;
}
