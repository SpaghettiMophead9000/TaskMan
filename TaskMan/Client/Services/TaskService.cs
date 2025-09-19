using System.Net.Http.Json;
using Task = TaskMan.Shared.Models.Task;

namespace TaskMan.Client.Services;

public class TaskService
{
    private readonly HttpClient _http;

    public TaskService(HttpClient http) => _http = http;

    public async Task<List<Task>> GetAllTasks() =>
        await _http.GetFromJsonAsync<List<Task>>("api/task") ?? new List<Task>();

    public async Task<Task?> GetTaskById(int id) =>
        await _http.GetFromJsonAsync<Task>($"api/task/{id}");

    public async Task<Task?> AddTask(Task task)
    {
        var response = await _http.PostAsJsonAsync("api/task", task);
        return await response.Content.ReadFromJsonAsync<Task>();
    }

    public async Task<bool> UpdateTask(Task task)
    {
        var response = await _http.PutAsJsonAsync($"api/task/{task.Id}", task);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteTask(int id)
    {
        var response = await _http.DeleteAsync($"api/task/{id}");
        return response.IsSuccessStatusCode;
    }
}