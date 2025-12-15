namespace Faas.Api.Features._Template.Domain;

/// <summary>
/// Domain entity representing a template resource.
/// Contains business logic and invariants.
/// </summary>
public sealed class TemplateEntity
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private TemplateEntity() { }

    public static TemplateEntity Create(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required", nameof(name));
        }

        return new TemplateEntity
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = description?.Trim(),
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(string? name, string? description)
    {
        if (name is not null)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be empty", nameof(name));
            }
            Name = name.Trim();
        }

        if (description is not null)
        {
            Description = description.Trim();
        }

        UpdatedAt = DateTime.UtcNow;
    }
}
