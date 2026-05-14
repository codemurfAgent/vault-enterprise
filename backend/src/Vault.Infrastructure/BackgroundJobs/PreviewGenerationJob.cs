namespace Vault.Infrastructure.BackgroundJobs;

public sealed class PreviewGenerationJob
{
    public Task GeneratePreviewAsync(Guid fileVersionId, CancellationToken cancellationToken)
    {
        // Generate PDF previews, image thumbnails, media probes and text extraction out of request path.
        return Task.CompletedTask;
    }
}
