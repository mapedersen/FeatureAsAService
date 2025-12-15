import { apiClient } from '@/shared/api/apiClient';

export interface Todo {
  id: string;
  title: string;
  description: string | null;
  isCompleted: boolean;
  createdAt: string;
  completedAt: string | null;
}

export interface CreateTodoRequest {
  title: string;
  description?: string;
}

export interface UpdateTodoRequest {
  title?: string;
  description?: string;
  isCompleted?: boolean;
}

export const todoApi = {
  list: () => apiClient.get<Todo[]>('/todos'),

  get: (id: string) => apiClient.get<Todo>(`/todos/${id}`),

  create: (data: CreateTodoRequest) => apiClient.post<Todo>('/todos', data),

  update: (id: string, data: UpdateTodoRequest) =>
    apiClient.put<Todo>(`/todos/${id}`, data),

  delete: (id: string) => apiClient.delete(`/todos/${id}`),
};
