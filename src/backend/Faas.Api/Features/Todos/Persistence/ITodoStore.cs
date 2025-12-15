using Faas.Api.Features.Todos.Domain;

namespace Faas.Api.Features.Todos.Persistence;

/// <summary>
/// Storage interface for todo entities.
/// </summary>
public interface ITodoStore
{
    Task<Todo?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Todo>> GetAllAsync(CancellationToken ct = default);
    Task<Todo> CreateAsync(Todo todo, CancellationToken ct = default);
    Task<Todo> UpdateAsync(Todo todo, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}
