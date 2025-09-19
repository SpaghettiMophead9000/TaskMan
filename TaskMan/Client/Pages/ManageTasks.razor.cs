using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using TaskMan.Client.Services;

namespace TaskMan.Client.Pages;

public partial class ManageTasks : ComponentBase
{
    [Inject] private TaskService TaskService { get; set; }
    [Inject] private IJSRuntime Js { get; set; }
    private List<TaskMan.Shared.Models.Task> _tasks = new();
    private TaskMan.Shared.Models.Task _editModel = new();
    private bool _editing;
    private bool _isLoading = true;

    protected override async Task OnInitializedAsync()
    {
        await LoadTasks();
    }

    private async Task LoadTasks()
    {
        _isLoading = true;
        _tasks = await TaskService.GetAllTasks();
        _isLoading = false;
    }

    private void NewTask()
    {
        _editModel = new TaskMan.Shared.Models.Task { DueDate = DateTime.Today };
        _editing = true;
    }

    private void EditTask(TaskMan.Shared.Models.Task task)
    {
        _editModel = new TaskMan.Shared.Models.Task
        {
            Id = task.Id,
            Title = task.Title,
            Status = task.Status,
            DueDate = task.DueDate
        };
        _editing = true;
    }

    private async Task SaveTask()
    {
        if (_editModel.Id == 0)
            await TaskService.AddTask(_editModel);
        else
            await TaskService.UpdateTask(_editModel);

        _editing = false;
        await LoadTasks();
    }

    private async Task DeleteTask(int id)
    {
        var confirmed = await Js.InvokeAsync<bool>("confirm", $"Delete task {id}?");
        if (!confirmed) return;

        await TaskService.DeleteTask(id);
        await LoadTasks();
    }

    private void CancelEdit() => _editing = false;
}
