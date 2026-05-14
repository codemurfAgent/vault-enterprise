using MediatR;

namespace Vault.Application.Vaults.Queries;

public sealed record GetDashboardQuery(Guid UserId) : IRequest<DashboardDto>;

public sealed record DashboardDto(
    long StorageUsedBytes,
    long StorageLimitBytes,
    int VaultCount,
    int ActiveDeviceCount,
    int FailedSyncCount,
    IReadOnlyList<string> Recommendations);

public sealed class GetDashboardQueryHandler : IRequestHandler<GetDashboardQuery, DashboardDto>
{
    public Task<DashboardDto> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
    {
        var dto = new DashboardDto(
            StorageUsedBytes: 7_800_000_000_000,
            StorageLimitBytes: 12_000_000_000_000,
            VaultCount: 12,
            ActiveDeviceCount: 18,
            FailedSyncCount: 0,
            Recommendations: ["Enable immutable snapshots", "Review expired public links"]);

        return Task.FromResult(dto);
    }
}
