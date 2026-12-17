using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using TaskApi;

namespace TaskApi.Tests;

[TestClass]
public sealed class TaskApiTests
{
    private WebApplication app = null!;
    private HttpClient client = null!;

    [TestInitialize]
    public async Task StartApp()
    {
        app = Program.CreateApp([]);
        app.Urls.Add("http://127.0.0.1:0");
        await app.StartAsync();
        var addresses = app.Services.GetRequiredService<IServer>()
            .Features.Get<IServerAddressesFeature>()!;
        client = new HttpClient { BaseAddress = new Uri(addresses.Addresses.Single()) };
    }

    [TestCleanup]
    public async Task StopApp()
    {
        client?.Dispose();
        if (app is not null)
        {
            await app.DisposeAsync();
        }
    }

    [TestMethod]
    public async Task RootEndpointRemainsUnchanged()
    {
        Assert.AreEqual("Hello World!", await client.GetStringAsync("/"));
    }

    [TestMethod]
    public async Task CreatingWithoutPriorityDefaultsToMedium()
    {
        var response = await client.PostAsJsonAsync("/tasks", new { title = "Default" });

        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        var task = await response.Content.ReadFromJsonAsync<TaskItem>();
        Assert.IsNotNull(task);
        Assert.AreNotEqual(Guid.Empty, task.Id);
        Assert.AreEqual("Default", task.Title);
        Assert.AreEqual("Medium", task.Priority);
    }

    [TestMethod]
    [DataRow("Low", "Low")]
    [DataRow("medium", "Medium")]
    [DataRow("HIGH", "High")]
    public async Task CreatingWithPriorityStoresCanonicalValue(string input, string expected)
    {
        var response = await client.PostAsJsonAsync("/tasks", new { title = "Task", priority = input });

        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
        var task = await response.Content.ReadFromJsonAsync<TaskItem>();
        Assert.IsNotNull(task);
        Assert.AreEqual(expected, task.Priority);
    }

    [TestMethod]
    public async Task ListingFiltersByPriorityAndKeepsTasksAcrossRequests()
    {
        await client.PostAsJsonAsync("/tasks", new { title = "Low task", priority = "Low" });
        await client.PostAsJsonAsync("/tasks", new { title = "High task", priority = "High" });
        await client.PostAsJsonAsync("/tasks", new { title = "Default task" });

        var all = await client.GetFromJsonAsync<TaskItem[]>("/tasks");
        var high = await client.GetFromJsonAsync<TaskItem[]>("/tasks?priority=high");
        var low = await client.GetFromJsonAsync<TaskItem[]>("/tasks?priority=Low");
        var medium = await client.GetFromJsonAsync<TaskItem[]>("/tasks?priority=Medium");

        Assert.IsNotNull(all);
        Assert.HasCount(3, all);
        Assert.IsNotNull(high);
        Assert.HasCount(1, high);
        Assert.AreEqual("High task", high[0].Title);
        Assert.IsNotNull(low);
        Assert.HasCount(1, low);
        Assert.AreEqual("Low task", low[0].Title);
        Assert.IsNotNull(medium);
        Assert.HasCount(1, medium);
        Assert.AreEqual("Default task", medium[0].Title);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("urgent")]
    [DataRow("1")]
    public async Task InvalidCreatePriorityReturnsBadRequest(string priority)
    {
        var response = await client.PostAsJsonAsync("/tasks", new { title = "Task", priority });

        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        var tasks = await client.GetFromJsonAsync<TaskItem[]>("/tasks");
        Assert.IsNotNull(tasks);
        Assert.HasCount(0, tasks);
    }

    [TestMethod]
    public async Task InvalidCreateBodyReturnsBadRequest()
    {
        var numericPriority = await client.PostAsJsonAsync("/tasks", new { title = "Task", priority = 1 });
        var nullPriority = await client.PostAsJsonAsync("/tasks", new { title = "Task", priority = (string?)null });
        var missingTitle = await client.PostAsJsonAsync("/tasks", new { priority = "Low" });

        Assert.AreEqual(HttpStatusCode.BadRequest, numericPriority.StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, nullPriority.StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, missingTitle.StatusCode);
    }

    [TestMethod]
    [DataRow("/tasks?priority=")]
    [DataRow("/tasks?priority=urgent")]
    [DataRow("/tasks?priority=1")]
    [DataRow("/tasks?priority=Low&priority=High")]
    public async Task InvalidFilterReturnsBadRequest(string path)
    {
        var response = await client.GetAsync(path);

        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
