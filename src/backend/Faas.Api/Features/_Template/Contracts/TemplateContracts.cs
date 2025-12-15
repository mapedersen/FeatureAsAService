namespace Faas.Api.Features._Template.Contracts;

/// <summary>
/// Request to create a new template resource.
/// </summary>
public sealed record CreateTemplateRequest(
    string Name,
    string? Description);

/// <summary>
/// Request to update an existing template resource.
/// </summary>
public sealed record UpdateTemplateRequest(
    string? Name,
    string? Description);

/// <summary>
/// Response representing a template resource.
/// </summary>
public sealed record TemplateResponse(
    Guid Id,
    string Name,
    string? Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
