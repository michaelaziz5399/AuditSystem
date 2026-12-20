using AuditServer.DataBase.Dtos.AuditorDtos;

namespace AuditServer.Services.AuditorService
{
    public interface IAuditorRepo
    {
        Task<IEnumerable<AuditorResponseDto>> GetAllAuditorsAsync(string currentUserId, AuditorFilterDto? filter = null);
        Task<AuditorDetailsResponseDto?> GetAuditorByIdAsync(string id);
        Task<bool> ToggleActiveStatusAsync(string id);
        Task<bool> UpdateAuditorAsync(string id, UpdateAuditorDto dto);
        Task<(bool Success, string Message)> DeleteAuditorSafelyAsync(string id);
    }
}
