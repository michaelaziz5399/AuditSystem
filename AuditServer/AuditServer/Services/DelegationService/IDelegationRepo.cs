#region using
    using AuditServer.DataBase.Dtos.DelegationDtos;
    using AuditServer.DataBase.Enums;
#endregion

namespace AuditServer.Services.DelegationService;

public interface IDelegationRepo
{
    Task<IEnumerable<DelegationDto>> GetAllAsync(
        string currentUserId,
        int? targetRegionId = null,
        string? delegateeId = null,
        DelegationStatus? status = null);

    Task<DelegationDto?> GetByIdAsync(int id, string currentUserId);

    Task<DelegationDto> CreateAsync(string delegatorId, SaveDelegationDto dto);

    Task<DelegationDto?> UpdateAsync(int id, string currentUserId, SaveDelegationDto dto);

    Task<bool> DeleteAsync(int id, string currentUserId);

    Task<int> SyncStatusesAsync(DateTime? asOfDateUtc = null);
}