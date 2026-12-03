using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Olivitec.AgentLab.Api.Tests;

public sealed class ManageTaskEndpointTests
{
    [Fact]
    public async Task GetTasksReturnsEmptyArrayBeforeAnyTaskIsCreated()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/tasks");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var tasks = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(0, tasks.GetArrayLength());
    }

    [Fact]
    public async Task GetTasksReturnsPendingAndCompletedTasksInAscendingIdOrder()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var (firstLocation, firstTask) = await CreateTaskAsync(client, "Review pull request");
        var (_, secondTask) = await CreateTaskAsync(client, "Write documentation");
        using var completeResponse = await client.PatchAsync($"{firstLocation}/complete", null);
        Assert.Equal(HttpStatusCode.OK, completeResponse.StatusCode);

        using var response = await client.GetAsync("/tasks");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var tasks = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(2, tasks.GetArrayLength());
        var firstId = tasks[0].GetProperty("id").GetInt64();
        var secondId = tasks[1].GetProperty("id").GetInt64();
        Assert.Equal(firstTask.GetProperty("id").GetInt64(), firstId);
        Assert.Equal(firstTask.GetProperty("title").GetString(), tasks[0].GetProperty("title").GetString());
        Assert.True(tasks[0].GetProperty("isCompleted").GetBoolean());
        Assert.True(JsonElement.DeepEquals(secondTask, tasks[1]));
        Assert.False(tasks[1].GetProperty("isCompleted").GetBoolean());
        Assert.True(firstId < secondId);
    }

    [Fact]
    public async Task GetTaskAtCreationLocationReturnsTheCreatedTask()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var (location, createdTask) = await CreateTaskAsync(client, "Review pull request");

        using var response = await client.GetAsync(location);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var task = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(JsonElement.DeepEquals(createdTask, task));
    }

    [Fact]
    public async Task PatchCompleteReturnsTheSameCompletedTaskOnRepeatedRequests()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var (location, createdTask) = await CreateTaskAsync(client, "Review pull request");

        using var response = await client.PatchAsync($"{location}/complete", null);
        using var repeatedResponse = await client.PatchAsync($"{location}/complete", null);
        using var getResponse = await client.GetAsync(location);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, repeatedResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var task = await response.Content.ReadFromJsonAsync<JsonElement>();
        var repeatedTask = await repeatedResponse.Content.ReadFromJsonAsync<JsonElement>();
        var storedTask = await getResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(createdTask.GetProperty("id").GetInt64(), task.GetProperty("id").GetInt64());
        Assert.Equal(createdTask.GetProperty("title").GetString(), task.GetProperty("title").GetString());
        Assert.True(task.GetProperty("isCompleted").GetBoolean());
        Assert.True(JsonElement.DeepEquals(task, repeatedTask));
        Assert.True(JsonElement.DeepEquals(task, storedTask));
    }

    [Theory]
    [InlineData("GET", "/tasks/123")]
    [InlineData("PATCH", "/tasks/123/complete")]
    [InlineData("DELETE", "/tasks/123")]
    public async Task TaskOperationReturnsNotFoundWhenIdDoesNotExist(string method, string path)
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(new HttpMethod(method), path);

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DeleteRemovesTheTaskAndItsIdIsNotReused(bool complete)
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var (_, remainingTask) = await CreateTaskAsync(client, "Keep this task");
        var (location, deletedTask) = await CreateTaskAsync(client, "Delete this task");
        if (complete)
        {
            using var completeResponse = await client.PatchAsync($"{location}/complete", null);
            Assert.Equal(HttpStatusCode.OK, completeResponse.StatusCode);
        }

        using var response = await client.DeleteAsync(location);
        using var getResponse = await client.GetAsync(location);
        using var repeatedResponse = await client.DeleteAsync(location);
        using var listResponse = await client.GetAsync("/tasks");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsByteArrayAsync());
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, repeatedResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
        var tasks = await listResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(1, tasks.GetArrayLength());
        Assert.True(JsonElement.DeepEquals(remainingTask, tasks[0]));

        var (_, newTask) = await CreateTaskAsync(client, "Create another task");
        Assert.True(newTask.GetProperty("id").GetInt64() > deletedTask.GetProperty("id").GetInt64());
    }

    private static async Task<(Uri Location, JsonElement Task)> CreateTaskAsync(HttpClient client, string title)
    {
        using var response = await client.PostAsJsonAsync("/tasks", new { title });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var location = Assert.IsType<Uri>(response.Headers.Location);
        var task = await response.Content.ReadFromJsonAsync<JsonElement>();
        return (location, task);
    }
}
