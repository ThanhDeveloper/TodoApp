using TodoApp.Models;

namespace TodoApp.Services;

public interface ITaskService
{
    IReadOnlyList<TodoTask> GetAllTasks();
    TodoTask CreateTask(string title);
    TodoTask? UpdateTask(Guid id, string? title, bool? isCompleted, DateTime? dueDate);
    bool DeleteTask(Guid id);
}
