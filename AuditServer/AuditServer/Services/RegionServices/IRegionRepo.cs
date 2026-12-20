using AuditServer.DataBase.Dtos.RegionDtos;

namespace AuditServer.Services.RegionServices
{
    /// <summary>
    /// واجهة خدمة إدارة الأقاليم الجغرافية
    /// </summary>
    public interface IRegionRepo
    {
        Task<IEnumerable<RegionDto>> GetAllAsync(string? searchTerm = null);
        Task<RegionDto?> GetByIdAsync(int id);
        Task<RegionDto> CreateAsync(CreateRegionDto dto);
        Task<RegionDto?> UpdateAsync(int id, UpdateRegionDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
