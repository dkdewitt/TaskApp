export interface Task {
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
