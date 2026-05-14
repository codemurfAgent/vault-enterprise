using Vault.Application.Common.Interfaces;

namespace Vault.Infrastructure.Storage;

public sealed class LocalObjectStorageProvider : IObjectStorageProvider
{
    private readonly string _root;

    public LocalObjectStorageProvider(string root)
    {
        _root = root;
        Directory.CreateDirectory(_root);
    }

    public Task<MultipartUploadSession> StartMultipartUploadAsync(string objectKey, string contentType, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(Path.Combine(_root, Path.GetDirectoryName(objectKey) ?? string.Empty));
        return Task.FromResult(new MultipartUploadSession(Guid.NewGuid().ToString("N"), objectKey));
    }

    public async Task UploadPartAsync(string uploadId, int partNumber, Stream content, string checksumSha256, CancellationToken cancellationToken)
    {
        var path = Path.Combine(_root, "multipart", uploadId);
        Directory.CreateDirectory(path);
        await using var target = File.Create(Path.Combine(path, $"{partNumber:D8}.part"));
        await content.CopyToAsync(target, cancellationToken);
    }

    public Task<StoredObject> CompleteMultipartUploadAsync(string uploadId, CancellationToken cancellationToken)
    {
        // Production implementation merges ordered parts, validates checksum, deduplicates and persists metadata.
        return Task.FromResult(new StoredObject(uploadId, 0, string.Empty));
    }

    public Task<Stream> OpenReadAsync(string objectKey, CancellationToken cancellationToken)
    {
        return Task.FromResult<Stream>(File.OpenRead(Path.Combine(_root, objectKey)));
    }

    public Task DeleteAsync(string objectKey, CancellationToken cancellationToken)
    {
        var path = Path.Combine(_root, objectKey);
        if (File.Exists(path)) File.Delete(path);
        return Task.CompletedTask;
    }
}
