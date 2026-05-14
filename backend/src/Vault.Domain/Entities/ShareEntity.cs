using Vault.Domain.Common;

namespace Vault.Domain.Entities;

public sealed class ShareEntity : AuditableEntity
{
    public string ResourceType { get; set; } = "file";
    public Guid ResourceId { get; set; }
    public byte[] TokenHash { get; set; } = [];
    public string? PasswordHash { get; set; }
    public string Permission { get; set; } = "view";
    public DateTimeOffset? ExpiresAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
}
