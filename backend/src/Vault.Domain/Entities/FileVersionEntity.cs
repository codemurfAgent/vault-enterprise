using Vault.Domain.Common;

namespace Vault.Domain.Entities;

public sealed class FileVersionEntity : AuditableEntity
{
    public Guid FileId { get; set; }
    public int VersionNumber { get; set; }
    public string ObjectKey { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public byte[] ChecksumSha256 { get; set; } = [];
}
