using Vault.Domain.Common;

namespace Vault.Domain.Entities;

public sealed class FileEntity : AuditableEntity
{
    public Guid VaultId { get; set; }
    public Guid? FolderId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty;
    public string MimeType { get; set; } = "application/octet-stream";
    public long SizeBytes { get; set; }
    public byte[] ChecksumSha256 { get; set; } = [];
    public Guid? CurrentVersionId { get; set; }
    public bool IsLocked { get; set; }
    public Guid? LockedBy { get; set; }
    public ICollection<FileVersionEntity> Versions { get; set; } = new List<FileVersionEntity>();
}
