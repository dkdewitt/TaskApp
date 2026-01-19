import axios from 'axios';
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
