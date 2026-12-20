using AuditServer.DataBase.Dtos.GovernorateDtos;

namespace AuditServer.Services.GovernorateServices
{
    /// <summary>
    /// واجهة خدمة إدارة المحافظات
    /// </summary>
    public interface IGovernorateRepo
    {
        Task<IEnumerable<GovernorateDto>> GetAllAsync(int? regionId = null, string? searchTerm = null);
        Task<GovernorateDto?> GetByIdAsync(int id);
        Task<GovernorateDto> CreateAsync(CreateGovernorateDto dto);
        Task<GovernorateDto?> UpdateAsync(int id, UpdateGovernorateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
