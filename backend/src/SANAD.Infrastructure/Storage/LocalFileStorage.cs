using SANAD.Application.Features.Documents;

namespace SANAD.Infrastructure.Storage;

/// <summary>
/// Stores files on disk outside the web root under a GUID name (requirements FR-DOC-7).
/// The root folder comes from configuration (Storage:DocumentsRoot).
/// </summary>
public sealed class LocalFileStorage(string rootPath) : IFileStorage
{
    public async Task<string> SaveAsync(Stream content, string extension, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(rootPath);

        var relativePath = $"{Guid.NewGuid():N}{extension}";
        var fullPath = ResolvePath(relativePath);

        await using var file = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await content.CopyToAsync(file, cancellationToken);

        return relativePath;
    }

    public Stream Open(string relativePath) =>
        new FileStream(ResolvePath(relativePath), FileMode.Open, FileAccess.Read, FileShare.Read);

    private string ResolvePath(string relativePath)
    {
        var root = Path.GetFullPath(rootPath);
        var full = Path.GetFullPath(Path.Combine(root, relativePath));

        // Block path traversal: the resolved path must stay inside the root.
        if (!full.StartsWith(root, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Invalid file path.");
        }

        return full;
    }
}