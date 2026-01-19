import { useState, useEffect, useCallback } from 'react';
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
