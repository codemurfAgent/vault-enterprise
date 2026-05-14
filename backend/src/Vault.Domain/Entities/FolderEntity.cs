using Vault.Domain.Common;

namespace Vault.Domain.Entities;

public sealed class FolderEntity : AuditableEntity
{
    public Guid VaultId { get; set; }
    public Guid? ParentFolderId { get; set; }
    public string Name { get; set; } = string.Empty;
    public byte[] PathHash { get; set; } = [];
}
