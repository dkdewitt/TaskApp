#!/usr/bin/env python3
import os

components = {}

# App.tsx (simplified version that works)
components['task-management-frontend/src/App.tsx'] = '''import React, { useState } from 'react';
import { useTasks, useCategories, useTaskStatistics } from './hooks/useTasks';
import './App.css';

function App() {
  const [userId] = useState(1);
  const { tasks, pagination, loading, error, filter, setFilter, createTask, updateTask, deleteTask, refreshTasks } = useTasks(userId);
  const { categories } = useCategories(userId);
  const { statistics, refreshStatistics } = useTaskStatistics(userId);

  const [showForm, setShowForm] = useState(false);
  const [newTaskTitle, setNewTaskTitle] = useState('');
  const [newTaskDescription, setNewTaskDescription] = useState('');
  const [searchTerm, setSearchTerm] = useState('');

  const handleCreateTask = async (e: React.FormEvent) => {
    e.preventDefault();
    const success = await createTask({
      title: newTaskTitle,
      description: newTaskDescription,
      userId,
      priority: 1,
    });
    if (success) {
      setNewTaskTitle('');
      setNewTaskDescription('');
      setShowForm(false);
      refreshStatistics();
    }
  };

  const handleToggleComplete = async (taskId: number, isCompleted: boolean) => {
    await updateTask(taskId, { isCompleted: !isCompleted });
    refreshStatistics();
  };

  const handleDeleteTask = async (taskId: number) => {
    if (window.confirm('Delete this task?')) {
      await deleteTask(taskId);
      refreshStatistics();
    }
  };

  const handleSearch = () => {
    setFilter({ ...filter, searchTerm, page: 1 });
  };

  return (
    <div className="app">
      <header className="app-header">
        <h1>📋 Task Management System</h1>
        <p>Organize your work efficiently</p>
      </header>

      <main className="app-main">
        <div className="container">
          {statistics && (
            <div className="stats-panel">
              <h3>Statistics</h3>
              <div className="stats-grid">
                <div className="stat-card"><span>{statistics.total}</span><label>Total</label></div>
                <div className="stat-card"><span>{statistics.todo}</span><label>To Do</label></div>
                <div className="stat-card"><span>{statistics.inProgress}</span><label>In Progress</label></div>
                <div className="stat-card"><span>{statistics.done}</span><label>Done</label></div>
                <div className="stat-card"><span>{statistics.overdue}</span><label>Overdue</label></div>
              </div>
            </div>
          )}

          <div className="actions-bar">
            <button onClick={() => setShowForm(!showForm)} className="primary-button">
              {showForm ? '✕ Cancel' : '+ New Task'}
            </button>
            <button onClick={() => { refreshTasks(); refreshStatistics(); }} className="secondary-button">
              ↻ Refresh
            </button>
          </div>

          {showForm && (
            <form onSubmit={handleCreateTask} className="task-form">
              <h3>Create New Task</h3>
              <input
                type="text"
                placeholder="Task title"
                value={newTaskTitle}
                onChange={(e) => setNewTaskTitle(e.target.value)}
                required
              />
              <textarea
                placeholder="Description"
                value={newTaskDescription}
                onChange={(e) => setNewTaskDescription(e.target.value)}
                rows={4}
              />
              <button type="submit">Create Task</button>
            </form>
          )}

          <div className="search-bar">
            <input
              type="text"
              placeholder="Search tasks..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              onKeyPress={(e) => e.key === 'Enter' && handleSearch()}
            />
            <button onClick={handleSearch}>Search</button>
          </div>

          {loading ? (
            <div className="loading">Loading tasks...</div>
          ) : error ? (
            <div className="error">{error}</div>
          ) : tasks.length === 0 ? (
            <div className="empty">No tasks found. Create your first task!</div>
          ) : (
            <>
              <div className="task-count">
                Showing {tasks.length} of {pagination.totalCount} tasks
              </div>
              <div className="task-list">
                {tasks.map((task) => (
                  <div key={task.id} className={`task-card ${task.isCompleted ? 'completed' : ''}`}>
                    <div className="task-header">
                      <input
                        type="checkbox"
                        checked={task.isCompleted}
                        onChange={() => handleToggleComplete(task.id, task.isCompleted)}
                      />
                      <h4>{task.title}</h4>
                      <button onClick={() => handleDeleteTask(task.id)} className="delete-btn">Delete</button>
                    </div>
                    {task.description && <p>{task.description}</p>}
                    <div className="task-meta">
                      <span className={`priority-${task.priority}`}>
                        {['Low', 'Medium', 'High', 'Critical'][task.priority]}
                      </span>
                      {task.categoryName && <span className="category">{task.categoryName}</span>}
                      {task.dueDate && <span className="due-date">Due: {new Date(task.dueDate).toLocaleDateString()}</span>}
                    </div>
                  </div>
                ))}
              </div>
            </>
          )}
        </div>
      </main>

      <footer className="app-footer">
        <p>Built with React + .NET Core | Task Management MVP</p>
      </footer>
    </div>
  );
}

export default App;
'''

# App.css
components['task-management-frontend/src/App.css'] = '''* {
  box-sizing: border-box;
  margin: 0;
  padding: 0;
}

body {
  font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', 'Roboto', 'Oxygen', 'Ubuntu', 'Cantarell', sans-serif;
  background-color: #f3f4f6;
}

.app {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
}

.app-header {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  padding: 32px 24px;
  text-align: center;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
}

.app-header h1 {
  margin: 0 0 8px 0;
  font-size: 36px;
}

.app-main {
  flex: 1;
  padding: 24px;
}

.container {
  max-width: 1200px;
  margin: 0 auto;
}

.stats-panel {
  background: white;
  padding: 24px;
  border-radius: 8px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.1);
  margin-bottom: 24px;
}

.stats-panel h3 {
  margin: 0 0 16px 0;
  font-size: 20px;
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(120px, 1fr));
  gap: 16px;
}

.stat-card {
  padding: 16px;
  background: #f9fafb;
  border-radius: 8px;
  text-align: center;
}

.stat-card span {
  display: block;
  font-size: 32px;
  font-weight: 700;
  color: #1f2937;
}

.stat-card label {
  display: block;
  font-size: 13px;
  color: #6b7280;
  margin-top: 4px;
}

.actions-bar {
  display: flex;
  gap: 12px;
  margin-bottom: 24px;
}

.primary-button {
  padding: 12px 24px;
  background-color: #667eea;
  color: white;
  border: none;
  border-radius: 8px;
  font-size: 15px;
  font-weight: 600;
  cursor: pointer;
}

.primary-button:hover {
  background-color: #5568d3;
}

.secondary-button {
  padding: 12px 24px;
  background-color: white;
  color: #374151;
  border: 1px solid #d1d5db;
  border-radius: 8px;
  font-size: 15px;
  font-weight: 600;
  cursor: pointer;
}

.task-form {
  background: white;
  padding: 24px;
  border-radius: 8px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.1);
  margin-bottom: 24px;
}

.task-form h3 {
  margin: 0 0 16px 0;
}

.task-form input,
.task-form textarea {
  width: 100%;
  padding: 10px 12px;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  font-size: 14px;
  margin-bottom: 12px;
  font-family: inherit;
}

.task-form button {
  padding: 10px 20px;
  background-color: #3b82f6;
  color: white;
  border: none;
  border-radius: 6px;
  font-size: 14px;
  font-weight: 600;
  cursor: pointer;
}

.search-bar {
  display: flex;
  gap: 12px;
  margin-bottom: 20px;
  background: white;
  padding: 16px;
  border-radius: 8px;
  box-shadow: 0 1px 3px rgba(0,0,0,0.1);
}

.search-bar input {
  flex: 1;
  padding: 10px 12px;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  font-size: 14px;
}

.search-bar button {
  padding: 10px 20px;
  background-color: #3b82f6;
  color: white;
  border: none;
  border-radius: 6px;
  cursor: pointer;
}

.task-count {
  font-size: 14px;
  color: #6b7280;
  margin-bottom: 12px;
}

.task-list {
  display: flex;
  flex-direction: column;
}

.task-card {
  background: white;
  padding: 16px;
  border-radius: 8px;
  box-shadow: 0 1px 3px rgba(0,0,0,0.1);
  margin-bottom: 12px;
  border: 1px solid #e5e7eb;
}

.task-card.completed {
  opacity: 0.7;
  background: #f9fafb;
}

.task-header {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 8px;
}

.task-header input[type="checkbox"] {
  width: 18px;
  height: 18px;
}

.task-header h4 {
  flex: 1;
  margin: 0;
  font-size: 16px;
}

.task-card.completed h4 {
  text-decoration: line-through;
  color: #6b7280;
}

.delete-btn {
  padding: 6px 12px;
  background-color: #ef4444;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 13px;
}

.task-card p {
  margin: 0 0 12px 30px;
  font-size: 14px;
  color: #4b5563;
}

.task-meta {
  display: flex;
  gap: 12px;
  margin-left: 30px;
  font-size: 12px;
}

.task-meta span {
  padding: 4px 10px;
  border-radius: 12px;
  font-weight: 500;
}

.priority-0 { background: #d1fae5; color: #065f46; }
.priority-1 { background: #dbeafe; color: #1e40af; }
.priority-2 { background: #fed7aa; color: #92400e; }
.priority-3 { background: #fecaca; color: #991b1b; }

.category {
  background: #e0e7ff;
  color: #3730a3;
}

.due-date {
  background: #f3f4f6;
  color: #374151;
}

.loading, .error, .empty {
  text-align: center;
  padding: 40px;
  font-size: 16px;
  color: #6b7280;
}

.error {
  color: #991b1b;
  background: #fee2e2;
  border-radius: 6px;
}

.app-footer {
  background-color: #1f2937;
  color: #9ca3af;
  padding: 20px;
  text-align: center;
  font-size: 14px;
}
'''

print("Creating React components...")
for filepath, content in components.items():
    os.makedirs(os.path.dirname(filepath), exist_ok=True)
    with open(filepath, 'w') as f:
        f.write(content)
    print(f"✓ Created {filepath}")

print(f"\n✓ Created {len(components)} component files!")
print("\n=== PROJECT COMPLETE ===")
