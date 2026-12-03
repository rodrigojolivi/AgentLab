using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Olivitec.AgentLab.Api.Tests;

public sealed class CreateTaskEndpointTests
{
    [Theory]
    [InlineData("Review pull request")]
    [InlineData("  Review pull request  ")]
    public async Task PostTasksReturnsCreatedTaskWithTrimmedTitleAndLocation(string title)
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync("/tasks", new { title });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var task = await response.Content.ReadFromJsonAsync<JsonElement>();
        var id = task.GetProperty("id").GetInt64();
        Assert.True(id > 0);
        Assert.Equal("Review pull request", task.GetProperty("title").GetString());
        Assert.False(task.GetProperty("isCompleted").GetBoolean());
        Assert.Equal($"/tasks/{id}", response.Headers.Location?.OriginalString);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{"title":null}""")]
    [InlineData("""{"title":""}""")]
    [InlineData("""{"title":"   "}""")]
    public async Task PostTasksReturnsBadRequestWhenTitleIsInvalid(string json)
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        using var response = await client.PostAsync("/tasks", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostTasksAssignsDistinctIdsToConcurrentRequestsWithSameTitle()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var firstClient = factory.CreateClient();
        using var secondClient = factory.CreateClient();
        var request = new { title = "Review pull request" };

        var firstRequest = firstClient.PostAsJsonAsync("/tasks", request);
        var secondRequest = secondClient.PostAsJsonAsync("/tasks", request);
        using var firstResponse = await firstRequest;
        using var secondResponse = await secondRequest;

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, secondResponse.StatusCode);
        var firstTask = await firstResponse.Content.ReadFromJsonAsync<JsonElement>();
        var secondTask = await secondResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.NotEqual(firstTask.GetProperty("id").GetInt64(), secondTask.GetProperty("id").GetInt64());
    }
}
