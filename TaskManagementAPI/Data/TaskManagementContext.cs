using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Data;

public class TaskManagementContext : DbContext
{
    public TaskManagementContext(DbContextOptions<TaskManagementContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Task> Tasks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Task>()
            .HasOne(t => t.User)
            .WithMany(u => u.Tasks)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Task>()
            .HasOne(t => t.Category)
            .WithMany(c => c.Tasks)
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Category>()
            .HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Name = "John Doe", Email = "john@example.com", CreatedAt = DateTime.UtcNow },
            new User { Id = 2, Name = "Jane Smith", Email = "jane@example.com", CreatedAt = DateTime.UtcNow }
        );

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Work", Color = "#3b82f6", UserId = 1, CreatedAt = DateTime.UtcNow },
            new Category { Id = 2, Name = "Personal", Color = "#10b981", UserId = 1, CreatedAt = DateTime.UtcNow },
            new Category { Id = 3, Name = "Shopping", Color = "#f59e0b", UserId = 2, CreatedAt = DateTime.UtcNow }
        );

        modelBuilder.Entity<Task>().HasData(
            new Task { Id = 1, Title = "Complete project proposal", Description = "Finish Q1 proposal", Status = TaskStatus.InProgress, Priority = TaskPriority.High, UserId = 1, CategoryId = 1, DueDate = DateTime.UtcNow.AddDays(3), CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Task { Id = 2, Title = "Buy groceries", Description = "Milk, eggs, bread", Status = TaskStatus.Todo, Priority = TaskPriority.Medium, UserId = 1, CategoryId = 2, DueDate = DateTime.UtcNow.AddDays(1), CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Task { Id = 3, Title = "Review code changes", Description = "Review PR #456", Status = TaskStatus.Todo, Priority = TaskPriority.High, UserId = 1, CategoryId = 1, DueDate = DateTime.UtcNow.AddHours(2), CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        );
    }
}
