namespace Olivitec.AgentLab.Api.Features.Tasks.Complete;

internal static class CompleteTaskEndpoint
{
    public static void Map(WebApplication app)
    {
        app.MapPatch("/tasks/{id:long}/complete", (long id, TaskStore store) =>
        {
            var task = store.Complete(id);
            return task is null ? Results.NotFound() : Results.Ok(task);
        });
    }
}
