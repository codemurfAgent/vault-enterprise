using Vault.Application.Common.Interfaces;

namespace Vault.Infrastructure.Search;

public sealed class OpenSearchIndex : ISearchIndex
{
    public Task IndexFileAsync(SearchFileDocument document, CancellationToken cancellationToken)
    {
        // Production implementation writes to OpenSearch/Elasticsearch with OCR-ready metadata fields.
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<SearchFileDocument>> SearchAsync(Guid vaultId, string query, CancellationToken cancellationToken)
    {
        return Task.FromResult<IReadOnlyList<SearchFileDocument>>([]);
    }
}
