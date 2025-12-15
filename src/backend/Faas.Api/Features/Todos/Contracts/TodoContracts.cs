namespace Faas.Api.Features.Todos.Contracts;

/// <summary>
/// Request to create a new todo item.
/// </summary>
public sealed record CreateTodoRequest(
    string Title,
    string? Description);

/// <summary>
/// Request to update an existing todo item.
/// </summary>
public sealed record UpdateTodoRequest(
    string? Title,
    string? Description,
    bool? IsCompleted);

/// <summary>
/// Response representing a todo item.
/// </summary>
public sealed record TodoResponse(
    Guid Id,
    string Title,
    string? Description,
    bool IsCompleted,
    DateTime CreatedAt,
    DateTime? CompletedAt);
