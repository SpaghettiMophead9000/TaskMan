using System.Net;
using System.Net.Http.Json;
using TaskMan.Client.Services;
using TaskMan.Shared.Models;
using Task = System.Threading.Tasks.Task;

namespace TaskMan.Client.Tests;

public class TaskServiceTests
{
    [Fact]
    public async Task GetAllTasks_ShouldReturnTasks()
    {
        var handler = new FakeHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new[] {
                    new TaskMan.Shared.Models.Task { Id = 1, Title = "Fake", 
                        Status = Status.New, DueDate = DateTime.Today }
                })
            });

        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("http://localhost") };
        var service = new TaskService(httpClient);

        var tasks = await service.GetAllTasks();

        Assert.Single(tasks);
        Assert.Equal("Fake", tasks[0].Title);
    }

    private class FakeHttpMessageHandler : HttpMessageHandler
    {
        private readonly HttpResponseMessage _response;
        public FakeHttpMessageHandler(HttpResponseMessage response) => _response = response;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(_response);
    }
}