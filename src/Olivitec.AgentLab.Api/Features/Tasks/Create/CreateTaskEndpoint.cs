namespace Olivitec.AgentLab.Api.Features.Tasks.Create;

internal static class CreateTaskEndpoint
{
    public static void Map(WebApplication app)
    {
        app.MapPost("/tasks", (CreateTaskRequest? request, TaskStore store) =>
        {
            if (string.IsNullOrWhiteSpace(request?.Title))
            {
                return Results.BadRequest();
            }

            var task = store.Create(request.Title.Trim());
            return Results.Created($"/tasks/{task.Id}", task);
        });
    }
}
