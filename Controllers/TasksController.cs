using Microsoft.AspNetCore.Mvc;
using TaskTrackerAPI.Models;
using TaskTrackerAPI.Repository;

namespace TaskTrackerAPI.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskRepository _repository;

    public TasksController(ITaskRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_repository.GetAll());
    }

    [HttpPost("bug")]
    public IActionResult CreateBug([FromBody] BugReportTask task)
    {
        _repository.Add(task);
        return Ok(task);
    }

    [HttpPut("{id}/complete")]
    public IActionResult Complete(Guid id)
    {
        var task = _repository.GetById(id);

        if (task == null)
            return NotFound();

        task.CompleteTask();

        return Ok(task);
    }
}