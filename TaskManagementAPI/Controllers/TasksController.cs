using Microsoft.AspNetCore.Mvc;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Services;

namespace TaskManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly ILogger<TasksController> _logger;

    public TasksController(ITaskService taskService, ILogger<TasksController> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<TaskResponse>>> GetTasks([FromQuery] int userId, [FromQuery] TaskFilterQuery filter)
    {
        try
        {
            if (userId <= 0)
                return BadRequest(new { message = "Valid userId is required" });

            var result = await _taskService.GetTasksAsync(userId, filter);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving tasks for user {UserId}", userId);
            return StatusCode(500, new { message = "An error occurred while retrieving tasks" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TaskResponse>> GetTask(int id, [FromQuery] int userId)
    {
        try
        {
            if (userId <= 0)
                return BadRequest(new { message = "Valid userId is required" });

            var task = await _taskService.GetTaskByIdAsync(id, userId);
            if (task == null)
                return NotFound(new { message = "Task not found" });

            return Ok(task);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving task {TaskId}", id);
            return StatusCode(500, new { message = "An error occurred while retrieving the task" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<TaskResponse>> CreateTask([FromBody] CreateTaskRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var task = await _taskService.CreateTaskAsync(request);
            return CreatedAtAction(nameof(GetTask), new { id = task.Id, userId = task.UserId }, task);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating task");
            return StatusCode(500, new { message = "An error occurred while creating the task" });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TaskResponse>> UpdateTask(int id, [FromQuery] int userId, [FromBody] UpdateTaskRequest request)
    {
        try
        {
            if (userId <= 0)
                return BadRequest(new { message = "Valid userId is required" });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var task = await _taskService.UpdateTaskAsync(id, userId, request);
            if (task == null)
                return NotFound(new { message = "Task not found" });

            return Ok(task);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating task {TaskId}", id);
            return StatusCode(500, new { message = "An error occurred while updating the task" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteTask(int id, [FromQuery] int userId)
    {
        try
        {
            if (userId <= 0)
                return BadRequest(new { message = "Valid userId is required" });

            var result = await _taskService.DeleteTaskAsync(id, userId);
            if (!result)
                return NotFound(new { message = "Task not found" });

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting task {TaskId}", id);
            return StatusCode(500, new { message = "An error occurred while deleting the task" });
        }
    }

    [HttpGet("statistics")]
    public async Task<ActionResult<Dictionary<string, int>>> GetStatistics([FromQuery] int userId)
    {
        try
        {
            if (userId <= 0)
                return BadRequest(new { message = "Valid userId is required" });

            var stats = await _taskService.GetTaskStatisticsAsync(userId);
            return Ok(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving statistics for user {UserId}", userId);
            return StatusCode(500, new { message = "An error occurred while retrieving statistics" });
        }
    }
}
