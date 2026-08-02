using TodoApp.Models;

namespace TodoApp.Services;

public class TodoTaskService : ITaskService
{
    private readonly JsonTaskStore _store;
    private readonly List<TodoTask> _tasks;
    private readonly IReadOnlyList<TodoTask> _readOnlyTasks;

    public TodoTaskService(JsonTaskStore store)
    {
        _store = store;
        _tasks = _store.LoadTasks();
        _readOnlyTasks = _tasks.AsReadOnly();
    }

    public IReadOnlyList<TodoTask> GetAllTasks() => _readOnlyTasks;

    public TodoTask CreateTask(string title)
    {
        ValidateTitle(title);

        var task = new TodoTask
        {
            Title = title.Trim(),
            IsCompleted = false,
            DueDate = DateTime.Today.AddDays(1)
        };

        _tasks.Add(task);
        _store.SaveTasks(_tasks);
        return task;
    }

    public TodoTask? UpdateTask(Guid id, string? title, bool? isCompleted, DateTime? dueDate)
    {
        var task = _tasks.FirstOrDefault(x => x.Id == id);
        if (task is null)
        {
            return null;
        }

        if (title is not null)
        {
            ValidateTitle(title);
            task.Title = title.Trim();
        }

        if (isCompleted.HasValue)
        {
            task.IsCompleted = isCompleted.Value;
        }

        if (dueDate.HasValue)
        {
            if (dueDate.Value.Date < DateTime.Today)
            {
                throw new ArgumentOutOfRangeException(nameof(dueDate), "Due date cannot be in the past.");
            }

            task.DueDate = dueDate.Value;
        }

        _store.SaveTasks(_tasks);
        return task;
    }

    public bool DeleteTask(Guid id)
    {
        var removed = _tasks.RemoveAll(x => x.Id == id) > 0;
        if (removed)
        {
            _store.SaveTasks(_tasks);
        }

        return removed;
    }

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title is required.", nameof(title));
        }
    }
}
