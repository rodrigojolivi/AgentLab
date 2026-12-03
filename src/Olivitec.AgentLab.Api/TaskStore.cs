namespace Olivitec.AgentLab.Api;

internal sealed class TaskStore
{
    private readonly Lock gate = new();
    private readonly List<TaskItem> tasks = [];
    private long lastId;

    public TaskItem Create(string title)
    {
        lock (gate)
        {
            var task = new TaskItem(checked(lastId + 1), title, IsCompleted: false);
            tasks.Add(task);
            lastId = task.Id;
            return task;
        }
    }
}
