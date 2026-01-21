using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Data;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Services;
using Xunit;

namespace TaskManagementAPI.Tests;

public class TaskServiceTests
{
    private TaskManagementContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<TaskManagementContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new TaskManagementContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    [Fact]
    public async Task GetTasksAsync_ReturnsAllTasks_WhenNoFiltersApplied()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var service = new TaskService(context);

        // Act
        var result = await service.GetTasksAsync(userId: 1);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.Data);
        Assert.True(result.TotalCount > 0);
    }

    [Fact]
    public async Task CreateTaskAsync_CreatesTask_WithValidData()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var service = new TaskService(context);
        
        var request = new CreateTaskRequest
        {
            Title = "Test Task",
            Description = "Test Description",
            UserId = 1,
            Priority = 1
        };

        // Act
        var result = await service.CreateTaskAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Task", result.Title);
        Assert.Equal("Test Description", result.Description);
        Assert.Equal(1, result.UserId);
    }

    [Fact]
    public async Task GetTaskStatisticsAsync_ReturnsCorrectCounts()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var service = new TaskService(context);

        // Act
        var stats = await service.GetTaskStatisticsAsync(userId: 1);

        // Assert
        Assert.NotNull(stats);
        Assert.True(stats.ContainsKey("total"));
        Assert.True(stats.ContainsKey("todo"));
        Assert.True(stats.ContainsKey("inProgress"));
        Assert.True(stats.ContainsKey("done"));
    }

    [Fact]
    public async Task UpdateTaskAsync_UpdatesTask_WithValidData()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var service = new TaskService(context);
        
        var createRequest = new CreateTaskRequest
        {
            Title = "Original Title",
            Description = "Original Description",
            UserId = 1,
            Priority = 1
        };
        
        var created = await service.CreateTaskAsync(createRequest);
        
        var updateRequest = new UpdateTaskRequest
        {
            Title = "Updated Title",
            IsCompleted = true
        };

        // Act
        var updated = await service.UpdateTaskAsync(created.Id, updateRequest);

        // Assert
        Assert.NotNull(updated);
        Assert.Equal("Updated Title", updated.Title);
        Assert.True(updated.IsCompleted);
    }

    [Fact]
    public async Task DeleteTaskAsync_RemovesTask()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var service = new TaskService(context);
        
        var createRequest = new CreateTaskRequest
        {
            Title = "Task to Delete",
            UserId = 1,
            Priority = 1
        };
        
        var created = await service.CreateTaskAsync(createRequest);

        // Act
        await service.DeleteTaskAsync(created.Id);
        var task = await service.GetTaskByIdAsync(created.Id);

        // Assert
        Assert.Null(task);
    }
}
