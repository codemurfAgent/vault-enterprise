using Microsoft.EntityFrameworkCore;
using Vault.Application.Common.Interfaces;
using Vault.Domain.Entities;

namespace Vault.Infrastructure.Persistence;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options), IApplicationDbContext
{
    public DbSet<VaultEntity> Vaults => Set<VaultEntity>();
    public DbSet<FolderEntity> Folders => Set<FolderEntity>();
    public DbSet<FileEntity> Files => Set<FileEntity>();
    public DbSet<FileVersionEntity> FileVersions => Set<FileVersionEntity>();
    public DbSet<ShareEntity> Shares => Set<ShareEntity>();
    public DbSet<ActivityLogEntity> ActivityLogs => Set<ActivityLogEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VaultEntity>().HasQueryFilter(x => x.DeletedAt == null);
        modelBuilder.Entity<FileEntity>().HasQueryFilter(x => x.DeletedAt == null);
        modelBuilder.Entity<FolderEntity>().HasQueryFilter(x => x.DeletedAt == null);
        modelBuilder.Entity<FileEntity>().HasIndex(x => new { x.VaultId, x.FolderId });
        modelBuilder.Entity<FolderEntity>().HasIndex(x => new { x.VaultId, x.ParentFolderId });
        modelBuilder.Entity<ActivityLogEntity>().HasIndex(x => new { x.TenantId, x.EventType, x.CreatedAt });
    }
}
