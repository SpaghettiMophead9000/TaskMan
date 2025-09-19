using Microsoft.EntityFrameworkCore;
using TaskMan.Shared.Interfaces;
using Task = TaskMan.Shared.Models.Task;

namespace TaskMan.Server.Data;

public class DatabaseTaskRepository : ITaskRepository
{
    private readonly TaskManDbContext _context;

    public DatabaseTaskRepository(TaskManDbContext context)
    {
        _context = context;
    }

    public async Task<Task> InsertNewTask(Task task)
    {
        await _context.Tasks.AddAsync(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<List<Task>> GetAll()
    {
        return await _context.Tasks.ToListAsync();
    }

    public async Task<Task?> GetById(int id)
    {
       return await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<bool> Update(Task task)
    {
        var exists = await _context.Tasks.AsNoTracking().AnyAsync(t => t.Id == task.Id);
        if (!exists) return false;
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveById(int id)
    {
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        if (task == null) return false;
        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
        return true;
    }
}