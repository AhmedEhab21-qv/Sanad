using Microsoft.EntityFrameworkCore;
using SANAD.Application.Features.Documents;
using SANAD.Domain.Entities;

namespace SANAD.Infrastructure.Persistence.Repositories;

public sealed class DocumentRepository(AppDbContext context) : IDocumentRepository
{
    private DbSet<Document> Documents => context.Set<Document>();

    public async Task<Document?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await Documents.FirstOrDefaultAsync(document => document.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Document>> ListByCaseAsync(Guid caseId, CancellationToken cancellationToken = default) =>
        await Documents
            .AsNoTracking()
            .Where(document => document.CaseId == caseId)
            .OrderBy(document => document.UploadedAt)
            .ToListAsync(cancellationToken);

    public async Task<int> CountActiveByCaseAsync(Guid caseId, CancellationToken cancellationToken = default) =>
        await Documents.CountAsync(document => document.CaseId == caseId, cancellationToken);

    public async Task AddAsync(Document document, CancellationToken cancellationToken = default)
    {
        Documents.Add(document);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Document document, CancellationToken cancellationToken = default)
    {
        // GetByIdAsync returns a tracked entity, so SaveChanges persists the changes.
        await context.SaveChangesAsync(cancellationToken);
    }
}