using TodoApp.Models;
using TodoApp.Services;

var dataPath = Path.Combine(AppContext.BaseDirectory, "tasks.json");
var store = new JsonTaskStore(dataPath);
var service = new TodoTaskService(store);

if (service.GetAllTasks().Count == 0)
{
    service.CreateTask("Review sprint plan");
    service.CreateTask("Write documentation");
}

while (true)
{
    Console.Clear();
    Console.WriteLine("Todo App");
    Console.WriteLine("1. View tasks");
    Console.WriteLine("2. Add task");
    Console.WriteLine("3. Update task");
    Console.WriteLine("4. Delete task");
    Console.WriteLine("5. Exit");
    Console.Write("Choose an option: ");

    var option = Console.ReadLine();

    switch (option)
    {
        case "1":
            ShowTasks(service.GetAllTasks());
            break;
        case "2":
            AddTask(service);
            break;
        case "3":
            UpdateTask(service);
            break;
        case "4":
            DeleteTask(service);
            break;
        case "5":
            return;
        default:
            Console.WriteLine("Invalid option");
            break;
    }

    Console.WriteLine("Press Enter to continue...");
    Console.ReadLine();
}

static void ShowTasks(IEnumerable<TodoTask> tasks)
{
    Console.Clear();
    Console.WriteLine("Tasks:");
    var taskList = tasks.ToList();

    if (taskList.Count == 0)
    {
        Console.WriteLine("No tasks available.");
        return;
    }

    foreach (var task in taskList)
    {
        Console.WriteLine($"{task.Id} | {(task.IsCompleted ? "[x]" : "[ ]")} {task.Title} | Due: {task.DueDate:yyyy-MM-dd}");
    }
}

static void AddTask(ITaskService service)
{
    Console.Write("Enter title: ");
    var title = Console.ReadLine();

    try
    {
        service.CreateTask(title ?? string.Empty);
        Console.WriteLine("Task created.");
    }
    catch (ArgumentException exception)
    {
        Console.WriteLine(exception.Message);
    }
}

static void UpdateTask(ITaskService service)
{
    var tasks = service.GetAllTasks();
    ShowTasks(tasks);

    if (tasks.Count == 0)
    {
        return;
    }

    Console.Write("Enter task id: ");
    if (!Guid.TryParse(Console.ReadLine(), out var updateId))
    {
        Console.WriteLine("Invalid task id.");
        return;
    }

    Console.Write("Enter new title (leave blank to keep current): ");
    var newTitle = Console.ReadLine();
    Console.Write("Mark completed? (y/n, leave blank to keep current): ");
    if (!TryReadCompletedInput(out var completed))
    {
        Console.WriteLine("Invalid completion value. Use y, n, or leave blank.");
        return;
    }

    try
    {
        var updatedTask = service.UpdateTask(
            updateId,
            string.IsNullOrWhiteSpace(newTitle) ? null : newTitle,
            completed,
            null);

        Console.WriteLine(updatedTask is null ? "Task not found." : "Task updated.");
    }
    catch (ArgumentException exception)
    {
        Console.WriteLine(exception.Message);
    }
}

static void DeleteTask(ITaskService service)
{
    var tasks = service.GetAllTasks();
    ShowTasks(tasks);

    if (tasks.Count == 0)
    {
        return;
    }

    Console.Write("Enter task id to delete: ");
    if (!Guid.TryParse(Console.ReadLine(), out var deleteId))
    {
        Console.WriteLine("Invalid task id.");
        return;
    }

    Console.WriteLine(service.DeleteTask(deleteId) ? "Task deleted." : "Task not found.");
}

static bool TryReadCompletedInput(out bool? completed)
{
    var completedInput = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(completedInput))
    {
        completed = null;
        return true;
    }

    switch (completedInput.Trim().ToLowerInvariant())
    {
        case "y":
            completed = true;
            return true;
        case "n":
            completed = false;
            return true;
        default:
            completed = null;
            return false;
    }
}
