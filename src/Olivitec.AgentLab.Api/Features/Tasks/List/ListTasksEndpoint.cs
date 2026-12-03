namespace Olivitec.AgentLab.Api.Features.Tasks.List;

internal static class ListTasksEndpoint
{
    public static void Map(WebApplication app)
    {
        app.MapGet("/tasks", (TaskStore store) => TypedResults.Ok(store.List()));
    }
}
