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

app.Run();

public partial class Program { }
