using MediatR;
using Vault.Application.Common.Interfaces;

namespace Vault.Application.Files.Commands;

public sealed record StartMultipartUploadCommand(Guid VaultId, Guid? FolderId, string FileName, string ContentType, long SizeBytes) : IRequest<MultipartUploadSession>;

public sealed class StartMultipartUploadCommandHandler(IObjectStorageProvider storage) : IRequestHandler<StartMultipartUploadCommand, MultipartUploadSession>
{
    public Task<MultipartUploadSession> Handle(StartMultipartUploadCommand request, CancellationToken cancellationToken)
    {
        var objectKey = $"{request.VaultId:N}/{Guid.NewGuid():N}/{request.FileName}";
        return storage.StartMultipartUploadAsync(objectKey, request.ContentType, cancellationToken);
    }
}
