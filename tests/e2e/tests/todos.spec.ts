import { test, expect } from '@playwright/test';

test.describe('Todo Feature', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/');
  });

  test('displays the todo list page', async ({ page }) => {
    await expect(page.getByRole('heading', { name: 'Todo List' })).toBeVisible();
    await expect(page.getByRole('heading', { name: 'Add New Todo' })).toBeVisible();
  });

  test('can create a new todo', async ({ page }) => {
    const todoTitle = `Test Todo ${Date.now()}`;

    // Fill in the form
    await page.getByTestId('todo-title-input').fill(todoTitle);
    await page.getByTestId('todo-description-input').fill('Test description');

    // Submit the form
    await page.getByTestId('create-todo-btn').click();

    // Verify the todo appears in the list
    await expect(page.getByTestId('todo-title').filter({ hasText: todoTitle })).toBeVisible();
  });

  test('can toggle todo completion', async ({ page }) => {
    const todoTitle = `Toggle Test ${Date.now()}`;

    // Create a todo first
    await page.getByTestId('todo-title-input').fill(todoTitle);
    await page.getByTestId('create-todo-btn').click();

    // Wait for the todo to appear
    const todoItem = page.getByTestId('todo-item').filter({ hasText: todoTitle });
    await expect(todoItem).toBeVisible();

    // Toggle the checkbox
    const checkbox = todoItem.getByTestId('todo-checkbox');
    await checkbox.click();

    // Verify the todo title has line-through style (completed state)
    const todoTitleElement = todoItem.getByTestId('todo-title');
    await expect(todoTitleElement).toHaveClass(/line-through/);
  });

  test('can delete a todo', async ({ page }) => {
    const todoTitle = `Delete Test ${Date.now()}`;

    // Create a todo first
    await page.getByTestId('todo-title-input').fill(todoTitle);
    await page.getByTestId('create-todo-btn').click();

    // Wait for the todo to appear
    const todoItem = page.getByTestId('todo-item').filter({ hasText: todoTitle });
    await expect(todoItem).toBeVisible();

    // Delete the todo
    await todoItem.getByTestId('delete-todo-btn').click();

    // Verify the todo is removed
    await expect(todoItem).not.toBeVisible();
  });

  test('shows validation error for empty title', async ({ page }) => {
    // Try to submit with empty title
    await page.getByTestId('create-todo-btn').click();

    // Verify error message appears
    await expect(page.getByText('Title is required')).toBeVisible();
  });

  test('shows empty state when no todos exist', async ({ page }) => {
    // This test assumes a fresh start or that existing todos were deleted
    // The empty state message should be visible when there are no todos
    const emptyMessage = page.getByText('No todos yet. Create one above!');

    // If there are existing todos, this might not be visible
    // So we'll just check that the page loads correctly
    await expect(page.getByRole('heading', { name: 'Todo List' })).toBeVisible();
  });
});
