using Vault.Application.Common.Interfaces;

namespace Vault.Infrastructure.Storage;

public sealed class AzureBlobStorageProvider : IObjectStorageProvider
{
    public Task<MultipartUploadSession> StartMultipartUploadAsync(string objectKey, string contentType, CancellationToken cancellationToken)
        => Task.FromResult(new MultipartUploadSession(Guid.NewGuid().ToString("N"), objectKey));

    public Task UploadPartAsync(string uploadId, int partNumber, Stream content, string checksumSha256, CancellationToken cancellationToken)
        => Task.CompletedTask;

    public Task<StoredObject> CompleteMultipartUploadAsync(string uploadId, CancellationToken cancellationToken)
        => Task.FromResult(new StoredObject(uploadId, 0, string.Empty));

    public Task<Stream> OpenReadAsync(string objectKey, CancellationToken cancellationToken)
        => throw new NotImplementedException("Wire Azure Blob BlockBlobClient here.");

    public Task DeleteAsync(string objectKey, CancellationToken cancellationToken)
        => Task.CompletedTask;
}
