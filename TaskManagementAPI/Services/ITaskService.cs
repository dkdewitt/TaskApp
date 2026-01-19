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
