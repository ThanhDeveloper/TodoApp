using System.Text.Json;
using TodoApp.Models;

namespace TodoApp.Services;

public class JsonTaskStore
{
    private readonly string _filePath;

    public JsonTaskStore(string filePath)
    {
        _filePath = filePath;
    }

    public List<TodoTask> LoadTasks()
    {
        if (!File.Exists(_filePath))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath) ?? ".");
            File.WriteAllText(_filePath, "[]");
            return [];
        }

        try
        {
            var json = File.ReadAllText(_filePath);
            var tasks = JsonSerializer.Deserialize<List<TodoTask>>(json) ?? [];

            return [.. tasks
                .Where(task => !string.IsNullOrWhiteSpace(task.Title))
                .Select(task =>
                {
                    task.Title = task.Title.Trim();
                    return task;
                })];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    public void SaveTasks(IEnumerable<TodoTask> tasks)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath) ?? ".");
        var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }
}
