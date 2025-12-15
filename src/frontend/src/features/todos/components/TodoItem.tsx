import type { Todo } from '../api/todoApi';
import { Button } from '@/shared/components/Button';

interface TodoItemProps {
  todo: Todo;
  onToggle: (id: string) => void;
  onDelete: (id: string) => void;
}

export function TodoItem({ todo, onToggle, onDelete }: TodoItemProps) {
  return (
    <div
      className="flex items-center gap-4 rounded-lg border border-gray-200 bg-white p-4 shadow-sm dark:border-gray-700 dark:bg-gray-800"
      data-testid="todo-item"
    >
      <input
        type="checkbox"
        checked={todo.isCompleted}
        onChange={() => onToggle(todo.id)}
        className="h-5 w-5 rounded border-gray-300 text-blue-600 focus:ring-blue-500"
        data-testid="todo-checkbox"
      />

      <div className="flex-1">
        <h3
          className={`font-medium ${
            todo.isCompleted
              ? 'text-gray-400 line-through dark:text-gray-500'
              : 'text-gray-900 dark:text-gray-100'
          }`}
          data-testid="todo-title"
        >
          {todo.title}
        </h3>
        {todo.description && (
          <p className="mt-1 text-sm text-gray-500 dark:text-gray-400">
            {todo.description}
          </p>
        )}
        <p className="mt-1 text-xs text-gray-400">
          Created: {new Date(todo.createdAt).toLocaleDateString()}
          {todo.completedAt && (
            <> · Completed: {new Date(todo.completedAt).toLocaleDateString()}</>
          )}
        </p>
      </div>

      <Button
        variant="danger"
        size="sm"
        onClick={() => onDelete(todo.id)}
        data-testid="delete-todo-btn"
      >
        Delete
      </Button>
    </div>
  );
}
