namespace Olivitec.AgentLab.Api.Features.Health;

internal static class HealthEndpoint
{
    public static void Map(WebApplication app)
    {
        app.MapGet("/health", () => TypedResults.Ok(new { status = "ok" }));
    }
}
