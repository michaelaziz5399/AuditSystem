using AuditServer.DataBase.Dtos.RegionalDirectiveDto;

namespace AuditServer.Services.RegionalDirectiveServices
{
    public interface IRegionalDirectiveRepo
    {

        Task<IEnumerable<RegionalDirectiveSummaryDto>> GetAllAsync(string currentUserId, int? regionId = null);

        Task<RegionalDirectiveDetailsDto?> GetByIdAsync(int id, string currentUserId);

        Task<RegionalDirectiveDetailsDto> CreateAsync(CreateRegionalDirectiveDto dto, string currentUserId);

        Task<RegionalDirectiveDetailsDto?> UpdateAsync(int id, UpdateRegionalDirectiveDto dto, string currentUserId);

        Task<bool> DeleteAsync(int id, string currentUserId);
    }
}
