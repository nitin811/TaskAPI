using Microsoft.AspNetCore.Mvc;
using TasksApi.Models;

namespace TasksApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private static readonly List<TaskItem> Tasks =
    [
        new() { Id = 1, Title = "Set up Visual Studio project", IsCompleted = true },
        new() { Id = 2, Title = "Build CRUD endpoints", IsCompleted = false }
    ];

    // GET: api/tasks
    [HttpGet]
    public ActionResult<IEnumerable<TaskItem>> GetAll()
    {
        return Ok(Tasks);
    }

    // GET: api/tasks/1
    [HttpGet("{id:int}")]
    public ActionResult<TaskItem> GetById(int id)
    {
        var task = Tasks.FirstOrDefault(t => t.Id == id);
        if (task is null)
        {
            return NotFound();
        }
        return Ok(task);
    }

    // POST: api/tasks
    [HttpPost]
    public ActionResult<TaskItem> Create(TaskItem newTask)
    {
        var nextId = Tasks.Count > 0 ? Tasks.Max(t => t.Id) + 1 : 1;
        newTask.Id = nextId;
        Tasks.Add(newTask);

        return CreatedAtAction(nameof(GetById), new { id = newTask.Id }, newTask);
    }

    // PUT: api/tasks/1
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, TaskItem updatedTask)
    {
        var existing = Tasks.FirstOrDefault(t => t.Id == id);
        if (existing is null)
        {
            return NotFound();
        }

        existing.Title = updatedTask.Title;
        existing.IsCompleted = updatedTask.IsCompleted;
        return NoContent();
    }

    // DELETE: api/tasks/1
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var existing = Tasks.FirstOrDefault(t => t.Id == id);
        if (existing is null)
        {
            return NotFound();
        }

        Tasks.Remove(existing);
        return NoContent();
    }
}
