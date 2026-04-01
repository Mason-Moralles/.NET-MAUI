using System.Text;
using TaskManager.Models;

namespace TaskManager.Services;

public class CsvExportService
{
    public async Task<string> ExportTasksAsync(List<TaskItem> tasks)
    {
        var filePath = Path.Combine(FileSystem.AppDataDirectory, $"tasks_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

        var sb = new StringBuilder();
        sb.AppendLine("Id,Title,Description,DueDate,IsCompleted,Priority");

        foreach (var task in tasks)
        {
            sb.AppendLine($"{task.Id},{EscapeCsv(task.Title)},{EscapeCsv(task.Description)},{task.DueDate:yyyy-MM-dd},{task.IsCompleted},{(int)task.Priority}");
        }

        await File.WriteAllTextAsync(filePath, sb.ToString(), Encoding.UTF8);
        return filePath;
    }

    public async Task<List<TaskItem>> ImportTasksAsync(string filePath)
    {
        var tasks = new List<TaskItem>();
        var lines = await File.ReadAllLinesAsync(filePath, Encoding.UTF8);

        // Skip header
        foreach (var line in lines.Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            var fields = ParseCsvLine(line);
            if (fields.Count >= 6)
            {
                tasks.Add(new TaskItem
                {
                    Title = fields[1],
                    Description = fields[2],
                    DueDate = DateTime.TryParse(fields[3], out var date) ? date : DateTime.Today,
                    IsCompleted = bool.TryParse(fields[4], out var completed) && completed,
                    Priority = Enum.TryParse<TaskPriority>(fields[5], out var priority) ? priority : TaskPriority.Medium
                });
            }
        }

        return tasks;
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
        return value;
    }

    private static List<string> ParseCsvLine(string line)
    {
        var fields = new List<string>();
        var current = new StringBuilder();
        var inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            var c = line[i];
            if (c == '"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (c == ',' && !inQuotes)
            {
                fields.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }
        fields.Add(current.ToString());
        return fields;
    }
}
