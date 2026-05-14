using Microsoft.EntityFrameworkCore;
using Vault.Domain.Entities;

namespace Vault.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<VaultEntity> Vaults { get; }
    DbSet<FolderEntity> Folders { get; }
    DbSet<FileEntity> Files { get; }
    DbSet<FileVersionEntity> FileVersions { get; }
    DbSet<ShareEntity> Shares { get; }
    DbSet<ActivityLogEntity> ActivityLogs { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
