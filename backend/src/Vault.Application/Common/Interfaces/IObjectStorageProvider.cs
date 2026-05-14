namespace Vault.Application.Common.Interfaces;

public interface IObjectStorageProvider
{
    Task<MultipartUploadSession> StartMultipartUploadAsync(string objectKey, string contentType, CancellationToken cancellationToken);
    Task UploadPartAsync(string uploadId, int partNumber, Stream content, string checksumSha256, CancellationToken cancellationToken);
    Task<StoredObject> CompleteMultipartUploadAsync(string uploadId, CancellationToken cancellationToken);
    Task<Stream> OpenReadAsync(string objectKey, CancellationToken cancellationToken);
    Task DeleteAsync(string objectKey, CancellationToken cancellationToken);
}

public sealed record MultipartUploadSession(string UploadId, string ObjectKey);
public sealed record StoredObject(string ObjectKey, long SizeBytes, string ChecksumSha256);
