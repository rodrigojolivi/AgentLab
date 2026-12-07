using AgentLab.Api.Features.Health;
using AgentLab.Api.Features.Tasks;
using AgentLab.Api.Features.Tasks.Complete;
using AgentLab.Api.Features.Tasks.Create;
using AgentLab.Api.Features.Tasks.Delete;
using AgentLab.Api.Features.Tasks.GetById;
using AgentLab.Api.Features.Tasks.List;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<TaskStore>();
var app = builder.Build();

HealthEndpoint.Map(app);
CreateTaskEndpoint.Map(app);
ListTasksEndpoint.Map(app);
GetTaskByIdEndpoint.Map(app);
CompleteTaskEndpoint.Map(app);
DeleteTaskEndpoint.Map(app);

app.Run();

public partial class Program { }
