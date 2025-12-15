namespace Faas.Api.Features.Todos.Domain;

/// <summary>
/// Domain entity representing a todo item.
/// Encapsulates business logic and enforces invariants.
/// </summary>
public sealed class Todo
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsCompleted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    private Todo() { }

    public static Todo Create(string title, string? description)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title is required", nameof(title));
        }

        return new Todo
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = description?.Trim(),
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(string? title, string? description, bool? isCompleted)
    {
        if (title is not null)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Title cannot be empty", nameof(title));
            }
            Title = title.Trim();
        }

        if (description is not null)
        {
            Description = description.Trim();
        }

        if (isCompleted.HasValue)
        {
            SetCompletion(isCompleted.Value);
        }
    }

    public void Complete()
    {
        SetCompletion(true);
    }

    public void Uncomplete()
    {
        SetCompletion(false);
    }

    private void SetCompletion(bool completed)
    {
        if (completed && !IsCompleted)
        {
            IsCompleted = true;
            CompletedAt = DateTime.UtcNow;
        }
        else if (!completed && IsCompleted)
        {
            IsCompleted = false;
            CompletedAt = null;
        }
    }
}
