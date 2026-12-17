using System.Text.Json;

namespace TaskApi;

public sealed record CreateTaskRequest(string? Title, JsonElement Priority);

public sealed record TaskItem(Guid Id, string Title, string Priority);

public sealed class TaskStore
{
    private readonly List<TaskItem> tasks = [];
    private readonly Lock sync = new();

    public TaskItem Add(string title, string priority)
    {
        var task = new TaskItem(Guid.NewGuid(), title, priority);
        lock (sync)
        {
            tasks.Add(task);
        }

        return task;
    }

    public TaskItem[] GetAll(string? priority)
    {
        lock (sync)
        {
            return tasks.Where(task => priority is null || task.Priority == priority).ToArray();
        }
    }
}
