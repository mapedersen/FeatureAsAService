import type { FormEvent } from 'react';
import { useState } from 'react';
import { Button } from '@/shared/components/Button';
import { Input } from '@/shared/components/Input';
import type { CreateTodoRequest } from '../api/todoApi';

interface CreateTodoFormProps {
  onSubmit: (data: CreateTodoRequest) => Promise<void>;
}

export function CreateTodoForm({ onSubmit }: CreateTodoFormProps) {
  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();

    if (!title.trim()) {
      setError('Title is required');
      return;
    }

    try {
      setIsSubmitting(true);
      setError(null);
      await onSubmit({
        title: title.trim(),
        description: description.trim() || undefined,
      });
      setTitle('');
      setDescription('');
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to create todo');
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <form onSubmit={handleSubmit} className="space-y-4">
      <Input
        label="Title"
        value={title}
        onChange={(e) => setTitle(e.target.value)}
        placeholder="What needs to be done?"
        error={error && !title.trim() ? error : undefined}
        data-testid="todo-title-input"
      />

      <Input
        label="Description (optional)"
        value={description}
        onChange={(e) => setDescription(e.target.value)}
        placeholder="Add more details..."
        data-testid="todo-description-input"
      />

      {error && title.trim() && (
        <p className="text-sm text-red-500">{error}</p>
      )}

      <Button type="submit" disabled={isSubmitting} data-testid="create-todo-btn">
        {isSubmitting ? 'Creating...' : 'Add Todo'}
      </Button>
    </form>
  );
}
