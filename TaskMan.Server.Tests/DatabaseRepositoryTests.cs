using Microsoft.EntityFrameworkCore;
using TaskMan.Server.Data;
using TaskMan.Shared.Models;
using Task = System.Threading.Tasks.Task;

namespace TaskMan.Server.Tests;

public class DatabaseRepositoryTests : IDisposable
{
    private readonly DatabaseTaskRepository _repo;
    private readonly TaskManDbContext _context;

    public DatabaseRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<TaskManDbContext>()
            .UseInMemoryDatabase("TaskDb_" + Guid.NewGuid())
            .Options;
        _context = new TaskManDbContext(options);
        _repo = new DatabaseTaskRepository(_context);
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task InsertNewTask_ShouldAddTask()
    {
        var task = new Shared.Models.Task
            { Title = "Test", Status = Status.New, DueDate = DateTime.Today };

        var result = await _repo.InsertNewTask(task);

        Assert.True(result.Id > 0);
        Assert.NotNull(await _repo.GetById(result.Id));
    }
}