namespace Olivitec.AgentLab.Api.Features.Tasks.GetById;

internal static class GetTaskByIdEndpoint
{
    public static void Map(WebApplication app)
    {
        app.MapGet("/tasks/{id:long}", (long id, TaskStore store) =>
        {
            var task = store.Find(id);
            return task is null ? Results.NotFound() : Results.Ok(task);
        });
    }
}
