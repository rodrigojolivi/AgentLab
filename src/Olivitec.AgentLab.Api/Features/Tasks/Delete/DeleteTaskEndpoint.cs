namespace Olivitec.AgentLab.Api.Features.Tasks.Delete;

internal static class DeleteTaskEndpoint
{
    public static void Map(WebApplication app)
    {
        app.MapDelete("/tasks/{id:long}", (long id, TaskStore store) =>
            store.Delete(id) ? Results.NoContent() : Results.NotFound());
    }
}
