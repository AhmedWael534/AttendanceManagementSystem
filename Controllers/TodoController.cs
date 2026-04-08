using System;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AttendanceManagementSystem.Data;
using AttendanceManagementSystem.Models;

namespace AttendanceManagementSystem.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TodoController(AppDbContext dbContext) : ControllerBase
{
    private Guid GetUserId()
    {
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdStr, out var userId) ? userId : Guid.Empty;
    }

    [HttpPost("AddTask")]
    public IActionResult AddTask([FromBody] AddTaskRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.TaskDescription))
        {
            return BadRequest("Task description is required.");
        }

        var userId = GetUserId();
        var task = new TodoTask
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Date = DateTime.UtcNow.Date,
            TaskDescription = request.TaskDescription,
            TaskDetails = request.TaskDetails,
            Category = request.Category,
            SubCategory = request.SubCategory,
            Status = "Pending"
        };

        dbContext.TodoTasks.Add(task);
        dbContext.SaveChanges();

        return Ok(new { message = "Task added successfully.", task });
    }

    [HttpGet("MyTasks")]
    public IActionResult MyTasks()
    {
        var userId = GetUserId();
        var today = DateTime.UtcNow.Date;

        var tasks = dbContext.TodoTasks
            .Where(t => t.UserId == userId && t.Date.Date == today)
            .ToList();

        return Ok(tasks);
    }

    [HttpGet("MyTaskHistory")]
    public IActionResult MyTaskHistory()
    {
        var userId = GetUserId();

        var tasks = dbContext.TodoTasks
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.Date)
            .ToList();

        return Ok(tasks);
    }

    [HttpGet("PendingPreviousTasksCount")]
    public IActionResult PendingPreviousTasksCount()
    {
        var userId = GetUserId();
        var today = DateTime.UtcNow.Date;

        var count = dbContext.TodoTasks
            .Count(t => t.UserId == userId && t.Date.Date < today && t.Status == "Pending");

        return Ok(new { count });
    }

    [HttpPut("UpdateTaskStatus/{taskId}")]
    public IActionResult UpdateTaskStatus(Guid taskId, [FromBody] UpdateTaskStatusRequest request)
    {
        var userId = GetUserId();
        var task = dbContext.TodoTasks.FirstOrDefault(t => t.Id == taskId && t.UserId == userId);

        if (task == null) return NotFound(new { message = "Task not found." });

        if (request.Status == "Completed")
        {
            if (!request.AttendanceRecordId.HasValue || !request.ActualStartTime.HasValue || !request.ActualEndTime.HasValue)
                return BadRequest(new { message = "AttendanceRecordId, StartTime, and EndTime are required to complete a task." });

            var record = dbContext.AttendanceRecords.FirstOrDefault(r => r.Id == request.AttendanceRecordId.Value);
            if (record == null) return BadRequest(new { message = "Shift record not found." });

            DateTime localCheckIn = record.CheckInTime!.Value.AddHours(2);
            DateTime localCheckOut = (record.CheckOutTime ?? DateTime.UtcNow).AddHours(2);

            DateTime minAllowedStart = localCheckIn.AddMinutes(-1);
            DateTime maxAllowedEnd = localCheckOut.AddMinutes(1);

            // Calculate actual task start and end times based on the local check-in date
            DateTime taskStart = localCheckIn.Date + request.ActualStartTime.Value;
            if (taskStart < minAllowedStart) taskStart = taskStart.AddDays(1);
            DateTime taskEnd = localCheckIn.Date + request.ActualEndTime.Value;
            if (taskEnd < taskStart) taskEnd = taskEnd.AddDays(1);

            if (taskStart < minAllowedStart || taskEnd > maxAllowedEnd)
                return BadRequest(new { message = "Task times must be within your shift hours." });

            task.Status = "Completed";
            task.AttendanceRecordId = request.AttendanceRecordId;
            task.ActualStartTime = request.ActualStartTime;
            task.ActualEndTime = request.ActualEndTime;
            task.Duration = task.ActualEndTime.Value - task.ActualStartTime.Value;
            if (task.Duration < TimeSpan.Zero) task.Duration = task.Duration.Value.Add(TimeSpan.FromHours(24));
        }
        else
        {
            task.Status = request.Status;
        }

        dbContext.SaveChanges();
        return Ok(new { message = "Task status updated.", task });
    }

    [HttpPut("EditTask/{taskId}")]
    public IActionResult EditTask(Guid taskId, [FromBody] EditTaskRequest request)
    {
        var userId = GetUserId();
        var task = dbContext.TodoTasks.FirstOrDefault(t => t.Id == taskId && t.UserId == userId);
        if (task == null) return NotFound("Task not found.");

        if (!string.IsNullOrWhiteSpace(request.TaskDescription)) task.TaskDescription = request.TaskDescription;
        task.TaskDetails = request.TaskDetails;
        if (request.Category != null) task.Category = request.Category;
        if (request.SubCategory != null) task.SubCategory = request.SubCategory;

        dbContext.SaveChanges();
        return Ok(new { message = "Task updated.", task });
    }

    [HttpDelete("DeleteTask/{taskId}")]
    public IActionResult DeleteTask(Guid taskId)
    {
        var userId = GetUserId();
        var task = dbContext.TodoTasks.FirstOrDefault(t => t.Id == taskId && t.UserId == userId);
        if (task == null) return NotFound("Task not found.");

        dbContext.TodoTasks.Remove(task);
        dbContext.SaveChanges();
        return Ok(new { message = "Task deleted." });
    }

    [HttpGet("PendingPreviousTasks")]
    public IActionResult PendingPreviousTasks()
    {
        var userId = GetUserId();
        var today = DateTime.UtcNow.Date;
        var tasks = dbContext.TodoTasks
            .Where(t => t.UserId == userId && t.Date.Date < today && t.Status == "Pending")
            .ToList();

        return Ok(tasks);
    }

    [HttpPost("HandlePendingTasks")]
    public IActionResult HandlePendingTasks([FromBody] HandlePendingTasksRequest request)
    {
        var userId = GetUserId();
        var today = DateTime.UtcNow.Date;

        var tasks = dbContext.TodoTasks
            .Where(t => t.UserId == userId && request.TaskIds.Contains(t.Id) && t.Status == "Pending")
            .ToList();

        foreach (var task in tasks)
        {
            if (request.Action == "Add to Today")
            {
                task.Date = today;
            }
            else if (request.Action == "Ignore")
            {
                dbContext.TodoTasks.Remove(task);
            }
        }

        dbContext.SaveChanges();
        return Ok(new { message = "Tasks handled successfully." });
    }
}

public class UpdateTaskStatusRequest
{
    public string Status { get; set; } = "Pending";
    public Guid? AttendanceRecordId { get; set; }
    public TimeSpan? ActualStartTime { get; set; }
    public TimeSpan? ActualEndTime { get; set; }
}

public class EditTaskRequest
{
    public string TaskDescription { get; set; } = string.Empty;
    public string? TaskDetails { get; set; }
    public string? Category { get; set; }
    public string? SubCategory { get; set; }
}

public class HandlePendingTasksRequest
{
    public List<Guid> TaskIds { get; set; } = new();
    public string Action { get; set; } = string.Empty; // "Add to Today" or "Ignore"
}

public class AddTaskRequest
{
    public string TaskDescription { get; set; } = string.Empty;
    public string? TaskDetails { get; set; }
    public string? Category { get; set; }
    public string? SubCategory { get; set; }
}