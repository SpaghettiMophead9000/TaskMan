using Task = TaskMan.Shared.Models.Task;

namespace TaskMan.Shared.Interfaces;

public interface ITaskRepository
{
    Task<Task> InsertNewTask(Task task);
    Task<List<Task>> GetAll();
    Task<Task?> GetById(int id);
    Task<bool> Update(Task task);
    Task<bool> RemoveById(int id);
}