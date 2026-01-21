import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { tasksApi, categoriesApi } from '../services/api';
import { Task, CreateTaskRequest, UpdateTaskRequest, TaskFilterQuery, TaskStatistics, Category } from '../types';

// Query keys
export const taskKeys = {
  all: ['tasks'] as const,
  lists: () => [...taskKeys.all, 'list'] as const,
  list: (filters: TaskFilterQuery) => [...taskKeys.lists(), filters] as const,
  details: () => [...taskKeys.all, 'detail'] as const,
  detail: (id: number) => [...taskKeys.details(), id] as const,
  statistics: (userId: number) => [...taskKeys.all, 'statistics', userId] as const,
};

export const categoryKeys = {
  all: ['categories'] as const,
  list: (userId: number) => [...categoryKeys.all, userId] as const,
};

// Hook to fetch tasks with filters
export function useTasks(userId: number, filters: TaskFilterQuery = {}) {
  const queryClient = useQueryClient();

  const tasksQuery = useQuery({
    queryKey: taskKeys.list({ ...filters, userId }),
    queryFn: () => tasksApi.getTasks({ ...filters, userId }),
    staleTime: 30000, // Consider data fresh for 30 seconds
  });

  const createTaskMutation = useMutation({
    mutationFn: (newTask: CreateTaskRequest) => tasksApi.createTask(newTask),
    onSuccess: () => {
      // Invalidate and refetch tasks
      queryClient.invalidateQueries({ queryKey: taskKeys.lists() });
      queryClient.invalidateQueries({ queryKey: taskKeys.statistics(userId) });
    },
  });

  const updateTaskMutation = useMutation({
    mutationFn: ({ id, data }: { id: number; data: UpdateTaskRequest }) =>
      tasksApi.updateTask(id, data),
    onSuccess: (_, variables) => {
      // Invalidate task lists and specific task detail
      queryClient.invalidateQueries({ queryKey: taskKeys.lists() });
      queryClient.invalidateQueries({ queryKey: taskKeys.detail(variables.id) });
      queryClient.invalidateQueries({ queryKey: taskKeys.statistics(userId) });
    },
  });

  const deleteTaskMutation = useMutation({
    mutationFn: (id: number) => tasksApi.deleteTask(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: taskKeys.lists() });
      queryClient.invalidateQueries({ queryKey: taskKeys.statistics(userId) });
    },
  });

  return {
    // Query results
    tasks: tasksQuery.data?.data || [],
    pagination: tasksQuery.data?.pagination || { totalCount: 0, page: 1, pageSize: 10, totalPages: 1 },
    isLoading: tasksQuery.isLoading,
    error: tasksQuery.error?.message || null,
    
    // Mutations
    createTask: createTaskMutation.mutateAsync,
    updateTask: (id: number, data: UpdateTaskRequest) => updateTaskMutation.mutateAsync({ id, data }),
    deleteTask: deleteTaskMutation.mutateAsync,
    
    // Mutation states
    isCreating: createTaskMutation.isPending,
    isUpdating: updateTaskMutation.isPending,
    isDeleting: deleteTaskMutation.isPending,
    
    // Refetch function
    refetch: tasksQuery.refetch,
  };
}

// Hook to fetch a single task
export function useTask(id: number) {
  return useQuery({
    queryKey: taskKeys.detail(id),
    queryFn: () => tasksApi.getTask(id),
    enabled: id > 0,
  });
}

// Hook to fetch task statistics
export function useTaskStatistics(userId: number) {
  return useQuery({
    queryKey: taskKeys.statistics(userId),
    queryFn: () => tasksApi.getStatistics(userId),
    staleTime: 30000,
  });
}

// Hook to fetch categories
export function useCategories(userId: number) {
  return useQuery({
    queryKey: categoryKeys.list(userId),
    queryFn: () => categoriesApi.getCategories(userId),
    staleTime: 300000, // Categories change rarely, cache for 5 minutes
  });
}
