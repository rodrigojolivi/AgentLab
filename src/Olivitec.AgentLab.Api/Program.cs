using Olivitec.AgentLab.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<TaskStore>();
var app = builder.Build();

app.MapGet("/health", () => TypedResults.Ok(new { status = "ok" }));
app.MapPost("/tasks", (CreateTaskRequest? request, TaskStore store) =>
{
    if (string.IsNullOrWhiteSpace(request?.Title))
    {
        return Results.BadRequest();
    }

    var task = store.Create(request.Title.Trim());
    return Results.Created($"/tasks/{task.Id}", task);
});

app.MapGet("/tasks", (TaskStore store) => TypedResults.Ok(store.List()));
app.MapGet("/tasks/{id:long}", (long id, TaskStore store) =>
{
    var task = store.Find(id);
    return task is null ? Results.NotFound() : Results.Ok(task);
});
app.MapPatch("/tasks/{id:long}/complete", (long id, TaskStore store) =>
{
    var task = store.Complete(id);
    return task is null ? Results.NotFound() : Results.Ok(task);
});
app.MapDelete("/tasks/{id:long}", (long id, TaskStore store) =>
    store.Delete(id) ? Results.NoContent() : Results.NotFound());

app.Run();

public partial class Program { }
