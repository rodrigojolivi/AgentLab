namespace Olivitec.AgentLab.Api.Features.Tasks;

internal sealed class TaskStore
{
    private readonly Lock gate = new();
    private readonly SortedDictionary<long, TaskItem> tasks = [];
    private long lastId;

    public TaskItem Create(string title)
    {
        lock (gate)
        {
            var task = new TaskItem(checked(lastId + 1), title, IsCompleted: false);
            tasks.Add(task.Id, task);
            lastId = task.Id;
            return task;
        }
    }

    public TaskItem[] List()
    {
        lock (gate)
        {
            return tasks.Values.ToArray();
        }
    }

    public TaskItem? Find(long id)
    {
        lock (gate)
        {
            return tasks.GetValueOrDefault(id);
        }
    }

    public TaskItem? Complete(long id)
    {
        lock (gate)
        {
            if (!tasks.TryGetValue(id, out var task))
            {
                return null;
            }

            var completedTask = task with { IsCompleted = true };
            tasks[id] = completedTask;
            return completedTask;
        }
    }

    public bool Delete(long id)
    {
        lock (gate)
        {
            return tasks.Remove(id);
        }
    }
}
