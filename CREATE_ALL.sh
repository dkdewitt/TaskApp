#!/bin/bash
# Complete Project File Generator

cd /mnt/c/Users/dkdew/repos/interview

echo "Creating all remaining backend files..."

# Create Services Interface
cat > TaskManagementAPI/Services/ITaskService.cs << 'EOF'
using TaskManagementAPI.DTOs;

namespace TaskManagementAPI.Services;

public interface ITaskService
{
    Task<PaginatedResponse<TaskResponse>> GetTasksAsync(int userId, TaskFilterQuery filter);
    Task<TaskResponse?> GetTaskByIdAsync(int id, int userId);
    Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request);
    Task<TaskResponse?> UpdateTaskAsync(int id, int userId, UpdateTaskRequest request);
    Task<bool> DeleteTaskAsync(int id, int userId);
    Task<Dictionary<string, int>> GetTaskStatisticsAsync(int userId);
}

public interface ICategoryService
{
    Task<List<CategoryResponse>> GetCategoriesAsync(int userId);
    Task<CategoryResponse?> GetCategoryByIdAsync(int id, int userId);
    Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request);
    Task<bool> DeleteCategoryAsync(int id, int userId);
}

public interface IUserService
{
    Task<List<UserResponse>> GetUsersAsync();
    Task<UserResponse?> GetUserByIdAsync(int id);
    Task<UserResponse> CreateUserAsync(CreateUserRequest request);
}
EOF

echo "Created ITaskService.cs"

# Create TaskService Implementation
cat > TaskManagementAPI/Services/TaskService.cs << 'EOF'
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
EOF

echo "Created TaskService.cs"

# Create Category and User Services
cat > TaskManagementAPI/Services/CategoryUserService.cs << 'EOF'
using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Data;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Services;

public class CategoryService : ICategoryService
{
    private readonly TaskManagementContext _context;

    public CategoryService(TaskManagementContext context)
    {
        _context = context;
    }

    public async Task<List<CategoryResponse>> GetCategoriesAsync(int userId)
    {
        return await _context.Categories
            .Where(c => c.UserId == userId)
            .Select(c => new CategoryResponse
            {
                Id = c.Id,
                Name = c.Name,
                Color = c.Color,
                UserId = c.UserId,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<CategoryResponse?> GetCategoryByIdAsync(int id, int userId)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
        if (category == null) return null;

        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            Color = category.Color,
            UserId = category.UserId,
            CreatedAt = category.CreatedAt
        };
    }

    public async Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request)
    {
        var category = new Category
        {
            Name = request.Name,
            Color = request.Color,
            UserId = request.UserId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            Color = category.Color,
            UserId = category.UserId,
            CreatedAt = category.CreatedAt
        };
    }

    public async Task<bool> DeleteCategoryAsync(int id, int userId)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
        if (category == null) return false;

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        return true;
    }
}

public class UserService : IUserService
{
    private readonly TaskManagementContext _context;

    public UserService(TaskManagementContext context)
    {
        _context = context;
    }

    public async Task<List<UserResponse>> GetUsersAsync()
    {
        return await _context.Users
            .Select(u => new UserResponse
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<UserResponse?> GetUserByIdAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return null;

        return new UserResponse
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            CreatedAt = user.CreatedAt
        };
    }

    public async Task<UserResponse> CreateUserAsync(CreateUserRequest request)
    {
        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (existingUser != null)
            throw new InvalidOperationException("User with this email already exists");

        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return new UserResponse
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            CreatedAt = user.CreatedAt
        };
    }
}
EOF

echo "Created CategoryUserService.cs"

echo "✓ All backend service files created!"

