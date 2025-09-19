using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskMan.Server.Data;
using TaskMan.Shared.Interfaces;
using Task = TaskMan.Shared.Models.Task;

namespace TaskMan.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TaskController : ControllerBase
{
    private readonly ITaskRepository _repository;

    public TaskController(ITaskRepository repository)
    {
        _repository = repository;
    }

    [HttpPost]
    public async Task<ActionResult<Task>> InsertNewTask([FromBody] Task task)
    {
        if (task == null)
            return BadRequest("Task cannot be null.");

        var created = await _repository.InsertNewTask(task);
        return CreatedAtAction(nameof(GetTaskById), new { id = created.Id }, created);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Task>>> GetAll()
    {
        var tasks = await _repository.GetAll();
        return Ok(tasks);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Task>> GetTaskById(int id)
    {
        var task = await _repository.GetById(id);
        return task == null ? NotFound($"Task {id} not found.") : Ok(task);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTask(int id, [FromBody] Task task)
    {
        if (id != task.Id)
            return BadRequest("Id in URL does not match Task object.");

        var success = await _repository.Update(task);
        return success ? NoContent() : NotFound($"Task {id} not found.");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> RemoveTaskById(int id)
    {
        var success = await _repository.RemoveById(id);
        return success ? NoContent() : NotFound($"Task {id} not found.");
    }
}