using AuditServer.DataBase.Dtos.BranchDtos;

namespace AuditServer.Services.BranchService
{
    /// <summary>
    /// واجهة خدمة إدارة الفروع وإحداثيات الـ Geofencing
    /// </summary>
    public interface IBranchRepo
    {
        Task<IEnumerable<BranchDto>> GetAllAsync(int? governorateId = null, int? regionId = null, string? searchTerm = null);
        Task<BranchDto?> GetByIdAsync(int id);
        Task<BranchDto> CreateAsync(CreateBranchDto dto);
        Task<BranchDto?> UpdateAsync(int id, UpdateBranchDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
