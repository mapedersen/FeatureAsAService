using Faas.Api.Features._Template.Domain;

namespace Faas.Api.Features._Template.Persistence;

/// <summary>
/// Storage interface for template entities.
/// Implementations can use in-memory, database, or other storage mechanisms.
/// </summary>
public interface ITemplateStore
{
    Task<TemplateEntity?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<TemplateEntity>> GetAllAsync(CancellationToken ct = default);
    Task<TemplateEntity> CreateAsync(TemplateEntity entity, CancellationToken ct = default);
    Task<TemplateEntity> UpdateAsync(TemplateEntity entity, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}
