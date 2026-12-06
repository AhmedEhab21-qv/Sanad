namespace SANAD.Application.Features.Documents;

/// <summary>Stores uploaded files outside the web root (requirements FR-DOC-7).</summary>
public interface IFileStorage
{
    /// <summary>Saves the stream under a generated name and returns the relative path.</summary>
    Task<string> SaveAsync(Stream content, string extension, CancellationToken cancellationToken = default);

    /// <summary>Opens a stored file for reading.</summary>
    Stream Open(string relativePath);
}