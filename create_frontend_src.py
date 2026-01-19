#!/usr/bin/env python3
import os

# Create all the source files
src_files = {}

# Types file
src_files['task-management-frontend/src/types/index.ts'] = '''export interface Task {
  id: number;
  title: string;
  description: string;
  status: TaskStatus;
  priority: TaskPriority;
  userId: number;
  categoryId?: number;
  categoryName?: string;
  dueDate?: string;
  isCompleted: boolean;
  createdAt: string;
  updatedAt: string;
}

export interface CreateTaskRequest {
  title: string;
  description: string;
  userId: number;
  categoryId?: number;
  dueDate?: string;
  priority: number;
}

export interface UpdateTaskRequest {
  title?: string;
  description?: string;
  status?: number;
  priority?: number;
  categoryId?: number;
  dueDate?: string;
  isCompleted?: boolean;
}

export interface Category {
  id: number;
  name: string;
  color: string;
  userId: number;
  createdAt: string;
}

export interface TaskFilterQuery {
  status?: number;
  priority?: number;
  categoryId?: number;
  isCompleted?: boolean;
  searchTerm?: string;
  sortBy?: string;
  sortDescending?: boolean;
  page?: number;
  pageSize?: number;
}

export interface PaginatedResponse<T> {
  data: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface TaskStatistics {
  total: number;
  todo: number;
  inProgress: number;
  done: number;
  blocked: number;
  overdue: number;
  completed: number;
  highPriority: number;
}

export enum TaskStatus {
  Todo = 0,
  InProgress = 1,
  Done = 2,
  Blocked = 3,
}

export enum TaskPriority {
  Low = 0,
  Medium = 1,
  High = 2,
  Critical = 3,
}
'''

# API Service
src_files['task-management-frontend/src/services/api.ts'] = '''import axios from 'axios';
import { Task, CreateTaskRequest, UpdateTaskRequest, Category, TaskFilterQuery, PaginatedResponse, TaskStatistics } from '../types';

const API_BASE_URL = 'http://localhost:5000/api';

const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: { 'Content-Type': 'application/json' },
});

export const tasksApi = {
  getTasks: async (userId: number, filter?: TaskFilterQuery): Promise<PaginatedResponse<Task>> => {
    const params = { userId, ...filter };
    const response = await apiClient.get<PaginatedResponse<Task>>('/tasks', { params });
    return response.data;
  },

  getTask: async (id: number, userId: number): Promise<Task> => {
    const response = await apiClient.get<Task>(`/tasks/${id}`, { params: { userId } });
    return response.data;
  },

  createTask: async (task: CreateTaskRequest): Promise<Task> => {
    const response = await apiClient.post<Task>('/tasks', task);
    return response.data;
  },

  updateTask: async (id: number, userId: number, task: UpdateTaskRequest): Promise<Task> => {
    const response = await apiClient.put<Task>(`/tasks/${id}`, task, { params: { userId } });
    return response.data;
  },

  deleteTask: async (id: number, userId: number): Promise<void> => {
    await apiClient.delete(`/tasks/${id}`, { params: { userId } });
  },

  getStatistics: async (userId: number): Promise<TaskStatistics> => {
    const response = await apiClient.get<TaskStatistics>('/tasks/statistics', { params: { userId } });
    return response.data;
  },
};

export const categoriesApi = {
  getCategories: async (userId: number): Promise<Category[]> => {
    const response = await apiClient.get<Category[]>('/categories', { params: { userId } });
    return response.data;
  },
};
'''

# Custom hooks
src_files['task-management-frontend/src/hooks/useTasks.ts'] = '''import { useState, useEffect, useCallback } from 'react';
import { tasksApi, categoriesApi } from '../services/api';
import { Task, Category, TaskFilterQuery, CreateTaskRequest, UpdateTaskRequest, TaskStatistics } from '../types';

export const useTasks = (userId: number, initialFilter?: TaskFilterQuery) => {
  const [tasks, setTasks] = useState<Task[]>([]);
  const [pagination, setPagination] = useState({ totalCount: 0, page: 1, pageSize: 10, totalPages: 0 });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [filter, setFilter] = useState<TaskFilterQuery>(initialFilter || {});

  const fetchTasks = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const response = await tasksApi.getTasks(userId, filter);
      setTasks(response.data);
      setPagination({ totalCount: response.totalCount, page: response.page, pageSize: response.pageSize, totalPages: response.totalPages });
    } catch (err) {
      setError('Failed to fetch tasks');
    } finally {
      setLoading(false);
    }
  }, [userId, filter]);

  useEffect(() => {
    fetchTasks();
  }, [fetchTasks]);

  const createTask = async (task: CreateTaskRequest) => {
    try {
      await tasksApi.createTask(task);
      await fetchTasks();
      return true;
    } catch (err) {
      setError('Failed to create task');
      return false;
    }
  };

  const updateTask = async (id: number, task: UpdateTaskRequest) => {
    try {
      await tasksApi.updateTask(id, userId, task);
      await fetchTasks();
      return true;
    } catch (err) {
      setError('Failed to update task');
      return false;
    }
  };

  const deleteTask = async (id: number) => {
    try {
      await tasksApi.deleteTask(id, userId);
      await fetchTasks();
      return true;
    } catch (err) {
      setError('Failed to delete task');
      return false;
    }
  };

  return { tasks, pagination, loading, error, filter, setFilter, createTask, updateTask, deleteTask, refreshTasks: fetchTasks };
};

export const useCategories = (userId: number) => {
  const [categories, setCategories] = useState<Category[]>([]);
  const [loading, setLoading] = useState(false);

  const fetchCategories = useCallback(async () => {
    setLoading(true);
    try {
      const data = await categoriesApi.getCategories(userId);
      setCategories(data);
    } catch (err) {
      console.error(err);
    } finally {
      setLoading(false);
    }
  }, [userId]);

  useEffect(() => {
    fetchCategories();
  }, [fetchCategories]);

  return { categories, loading, refreshCategories: fetchCategories };
};

export const useTaskStatistics = (userId: number) => {
  const [statistics, setStatistics] = useState<TaskStatistics | null>(null);
  const [loading, setLoading] = useState(false);

  const fetchStatistics = useCallback(async () => {
    setLoading(true);
    try {
      const data = await tasksApi.getStatistics(userId);
      setStatistics(data);
    } catch (err) {
      console.error(err);
    } finally {
      setLoading(false);
    }
  }, [userId]);

  useEffect(() => {
    fetchStatistics();
  }, [fetchStatistics]);

  return { statistics, loading, refreshStatistics: fetchStatistics };
};
'''

# Main App
src_files['task-management-frontend/src/main.tsx'] = '''import React from 'react';
import ReactDOM from 'react-dom/client';
import App from './App';

ReactDOM.createRoot(document.getElementById('root')!).render(
  <React.StrictMode>
    <App />
  </React.StrictMode>
);
'''

# Save all files
print("Creating React source files...")
for filepath, content in src_files.items():
    os.makedirs(os.path.dirname(filepath), exist_ok=True)
    with open(filepath, 'w') as f:
        f.write(content)
    print(f"✓ Created {filepath}")

print(f"\n✓ Created {len(src_files)} source files!")
