using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Data;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Services;

public class TaskService : ITaskService
{
    private readonly TaskManagementContext _context;

    public TaskService(TaskManagementContext context)
    {
        _context = context;
    }

    public async Task<PaginatedResponse<TaskResponse>> GetTasksAsync(int userId, TaskFilterQuery filter)
    {
        var query = _context.Tasks.Include(t => t.Category).Where(t => t.UserId == userId);

        if (filter.Status.HasValue)
            query = query.Where(t => (int)t.Status == filter.Status.Value);
        if (filter.Priority.HasValue)
            query = query.Where(t => (int)t.Priority == filter.Priority.Value);
        if (filter.CategoryId.HasValue)
            query = query.Where(t => t.CategoryId == filter.CategoryId.Value);
        if (filter.IsCompleted.HasValue)
            query = query.Where(t => t.IsCompleted == filter.IsCompleted.Value);
        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var searchLower = filter.SearchTerm.ToLower();
            query = query.Where(t => t.Title.ToLower().Contains(searchLower) || t.Description.ToLower().Contains(searchLower));
        }
        if (filter.DueDateFrom.HasValue)
            query = query.Where(t => t.DueDate >= filter.DueDateFrom.Value);
        if (filter.DueDateTo.HasValue)
            query = query.Where(t => t.DueDate <= filter.DueDateTo.Value);

        var totalCount = await query.CountAsync();

        query = filter.SortBy.ToLower() switch
        {
            "title" => filter.SortDescending ? query.OrderByDescending(t => t.Title) : query.OrderBy(t => t.Title),
            "duedate" => filter.SortDescending ? query.OrderByDescending(t => t.DueDate) : query.OrderBy(t => t.DueDate),
            "priority" => filter.SortDescending ? query.OrderByDescending(t => t.Priority) : query.OrderBy(t => t.Priority),
            "status" => filter.SortDescending ? query.OrderByDescending(t => t.Status) : query.OrderBy(t => t.Status),
            _ => filter.SortDescending ? query.OrderByDescending(t => t.CreatedAt) : query.OrderBy(t => t.CreatedAt)
        };

        var tasks = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(t => new TaskResponse
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = (int)t.Status,
                Priority = (int)t.Priority,
                UserId = t.UserId,
                CategoryId = t.CategoryId,
                CategoryName = t.Category != null ? t.Category.Name : null,
                DueDate = t.DueDate,
                IsCompleted = t.IsCompleted,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            })
            .ToListAsync();

        return new PaginatedResponse<TaskResponse>
        {
            Data = tasks,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<TaskResponse?> GetTaskByIdAsync(int id, int userId)
    {
        var task = await _context.Tasks.Include(t => t.Category).FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        if (task == null) return null;

        return new TaskResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = (int)task.Status,
            Priority = (int)task.Priority,
            UserId = task.UserId,
            CategoryId = task.CategoryId,
            CategoryName = task.Category?.Name,
            DueDate = task.DueDate,
            IsCompleted = task.IsCompleted,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }

    public async Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request)
    {
        var task = new Models.Task
        {
            Title = request.Title,
            Description = request.Description,
            UserId = request.UserId,
            CategoryId = request.CategoryId,
            DueDate = request.DueDate,
            Priority = (TaskPriority)request.Priority,
            Status = TaskStatus.Todo,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        return await GetTaskByIdAsync(task.Id, task.UserId) ?? throw new Exception("Failed to create task");
    }

    public async Task<TaskResponse?> UpdateTaskAsync(int id, int userId, UpdateTaskRequest request)
    {
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        if (task == null) return null;

        if (request.Title != null) task.Title = request.Title;
        if (request.Description != null) task.Description = request.Description;
        if (request.Status.HasValue) task.Status = (TaskStatus)request.Status.Value;
        if (request.Priority.HasValue) task.Priority = (TaskPriority)request.Priority.Value;
        if (request.CategoryId.HasValue) task.CategoryId = request.CategoryId.Value;
        if (request.DueDate.HasValue) task.DueDate = request.DueDate.Value;
        if (request.IsCompleted.HasValue)
        {
            task.IsCompleted = request.IsCompleted.Value;
            task.Status = request.IsCompleted.Value ? TaskStatus.Done : TaskStatus.Todo;
        }

        task.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await GetTaskByIdAsync(id, userId);
    }

    public async Task<bool> DeleteTaskAsync(int id, int userId)
    {
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        if (task == null) return false;

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Dictionary<string, int>> GetTaskStatisticsAsync(int userId)
    {
        var tasks = await _context.Tasks.Where(t => t.UserId == userId).ToListAsync();

        return new Dictionary<string, int>
        {
            ["total"] = tasks.Count,
            ["todo"] = tasks.Count(t => t.Status == TaskStatus.Todo),
            ["inProgress"] = tasks.Count(t => t.Status == TaskStatus.InProgress),
            ["done"] = tasks.Count(t => t.Status == TaskStatus.Done),
            ["blocked"] = tasks.Count(t => t.Status == TaskStatus.Blocked),
            ["overdue"] = tasks.Count(t => t.DueDate.HasValue && t.DueDate.Value < DateTime.UtcNow && !t.IsCompleted),
            ["completed"] = tasks.Count(t => t.IsCompleted),
            ["highPriority"] = tasks.Count(t => t.Priority >= TaskPriority.High)
        };
    }
}
