import React, { useState } from 'react';
import { useTasks, useTaskStatistics, useCategories } from './hooks/useTasksQuery';
import './App.css';

function App() {
  const [userId] = useState(1);
  const [filters, setFilters] = useState({});
  const { tasks, pagination, isLoading, error, createTask, updateTask, deleteTask, isCreating } = useTasks(userId, filters);
  const { data: statistics } = useTaskStatistics(userId);
  const { data: categories } = useCategories(userId);

  const [showForm, setShowForm] = useState(false);
  const [newTaskTitle, setNewTaskTitle] = useState('');
  const [newTaskDescription, setNewTaskDescription] = useState('');
  const [searchTerm, setSearchTerm] = useState('');

  const handleCreateTask = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await createTask({
        title: newTaskTitle,
        description: newTaskDescription,
        userId,
        priority: 1,
      });
      setNewTaskTitle('');
      setNewTaskDescription('');
      setShowForm(false);
    } catch (err) {
      console.error('Failed to create task:', err);
    }
  };

  const handleToggleComplete = async (taskId: number, isCompleted: boolean) => {
    try {
      await updateTask(taskId, { isCompleted: !isCompleted });
    } catch (err) {
      console.error('Failed to update task:', err);
    }
  };

  const handleDeleteTask = async (taskId: number) => {
    if (window.confirm('Delete this task?')) {
      try {
        await deleteTask(taskId);
      } catch (err) {
        console.error('Failed to delete task:', err);
      }
    }
  };

  const handleSearch = () => {
    setFilters({ ...filters, searchTerm, page: 1 });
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
            <button onClick={() => setShowForm(!showForm)} className="primary-button" disabled={isCreating}>
              {showForm ? '✕ Cancel' : '+ New Task'}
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

          {isLoading ? (
            <div className="loading">Loading tasks...</div>
          ) : error ? (
            <div className="error">{error.toString()}</div>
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
