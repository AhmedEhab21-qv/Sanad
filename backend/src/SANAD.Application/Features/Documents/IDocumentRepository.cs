using SANAD.Domain.Entities;

namespace SANAD.Application.Features.Documents;

public interface IDocumentRepository
{
    Task<Document?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Document>> ListByCaseAsync(Guid caseId, CancellationToken cancellationToken = default);

    /// <summary>Number of non-deleted documents of the case (approved decision 17: max 10).</summary>
    Task<int> CountActiveByCaseAsync(Guid caseId, CancellationToken cancellationToken = default);

    Task AddAsync(Document document, CancellationToken cancellationToken = default);

    Task UpdateAsync(Document document, CancellationToken cancellationToken = default);
}