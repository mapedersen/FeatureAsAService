using System.Collections.Concurrent;
using Faas.Api.Features.Todos.Domain;

namespace Faas.Api.Features.Todos.Persistence;

/// <summary>
/// In-memory implementation of ITodoStore for development and testing.
/// Data is lost when the application restarts.
/// </summary>
public sealed class InMemoryTodoStore : ITodoStore
{
    private readonly ConcurrentDictionary<Guid, Todo> _todos = new();

    public Task<Todo?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        _todos.TryGetValue(id, out var todo);
        return Task.FromResult(todo);
    }

    public Task<IReadOnlyList<Todo>> GetAllAsync(CancellationToken ct = default)
    {
        var todos = _todos.Values
            .OrderByDescending(t => t.CreatedAt)
            .ToList();

        return Task.FromResult<IReadOnlyList<Todo>>(todos);
    }

    public Task<Todo> CreateAsync(Todo todo, CancellationToken ct = default)
    {
        _todos[todo.Id] = todo;
        return Task.FromResult(todo);
    }

    public Task<Todo> UpdateAsync(Todo todo, CancellationToken ct = default)
    {
        _todos[todo.Id] = todo;
        return Task.FromResult(todo);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        return Task.FromResult(_todos.TryRemove(id, out _));
    }
}
