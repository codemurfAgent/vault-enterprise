namespace Vault.Application.Common.Interfaces;

public interface ISearchIndex
{
    Task IndexFileAsync(SearchFileDocument document, CancellationToken cancellationToken);
    Task<IReadOnlyList<SearchFileDocument>> SearchAsync(Guid vaultId, string query, CancellationToken cancellationToken);
}

public sealed record SearchFileDocument(Guid FileId, Guid VaultId, string Name, string MimeType, IReadOnlyList<string> Tags, IDictionary<string, string> Metadata);
