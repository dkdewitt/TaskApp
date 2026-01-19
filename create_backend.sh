#!/bin/bash

# Create Models
cat > TaskManagementAPI/Models/DomainModels.cs << 'EOF'
namespace TaskManagementAPI.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Task> Tasks { get; set; } = new List<Task>();
}

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = "#3b82f6";
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public User? User { get; set; }
    public ICollection<Task> Tasks { get; set; } = new List<Task>();
}

public class Task
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskStatus Status { get; set; } = TaskStatus.Todo;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public int UserId { get; set; }
    public int? CategoryId { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsCompleted { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public User? User { get; set; }
    public Category? Category { get; set; }
}

public enum TaskStatus
{
    Todo,
    InProgress,
    Done,
    Blocked
}

public enum TaskPriority
{
    Low,
    Medium,
    High,
    Critical
}
EOF

echo "Created DomainModels.cs"

