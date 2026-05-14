using Vault.Domain.Common;

namespace Vault.Domain.Entities;

public sealed class VaultEntity : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public VaultType Type { get; set; } = VaultType.Private;
    public Guid OwnerUserId { get; set; }
    public string StorageProvider { get; set; } = "local";
    public ICollection<FolderEntity> Folders { get; set; } = new List<FolderEntity>();
    public ICollection<FileEntity> Files { get; set; } = new List<FileEntity>();
}

public enum VaultType
{
    Private = 1,
    Team = 2,
    Offline = 3
}
