import { useTodos } from '../hooks/useTodos';
import { TodoItem } from './TodoItem';
import { CreateTodoForm } from './CreateTodoForm';

export function TodoList() {
  const { todos, isLoading, error, createTodo, toggleTodo, deleteTodo } =
    useTodos();

  if (isLoading) {
    return (
      <div className="flex justify-center p-8">
        <div className="text-gray-500">Loading todos...</div>
      </div>
    );
  }

  return (
    <div className="mx-auto max-w-2xl p-6">
      <h1 className="mb-8 text-3xl font-bold text-gray-900 dark:text-gray-100">
        Todo List
      </h1>

      <div className="mb-8 rounded-lg border border-gray-200 bg-white p-6 shadow-sm dark:border-gray-700 dark:bg-gray-800">
        <h2 className="mb-4 text-lg font-semibold text-gray-900 dark:text-gray-100">
          Add New Todo
        </h2>
        <CreateTodoForm onSubmit={createTodo} />
      </div>

      {error && (
        <div className="mb-4 rounded-lg bg-red-50 p-4 text-red-700 dark:bg-red-900/20 dark:text-red-400">
          {error}
        </div>
      )}

      <div className="space-y-3">
        {todos.length === 0 ? (
          <p className="text-center text-gray-500 dark:text-gray-400">
            No todos yet. Create one above!
          </p>
        ) : (
          todos.map((todo) => (
            <TodoItem
              key={todo.id}
              todo={todo}
              onToggle={toggleTodo}
              onDelete={deleteTodo}
            />
          ))
        )}
      </div>

      {todos.length > 0 && (
        <div className="mt-4 text-sm text-gray-500 dark:text-gray-400">
          {todos.filter((t) => t.isCompleted).length} of {todos.length} completed
        </div>
      )}
    </div>
  );
}
