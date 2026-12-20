using AuditServer.DataBase.Dtos.RoleDtos;

namespace AuditServer.Services.RoleServices;

/// <summary>
/// واجهة خدمة إدارة الأدوار الوظيفية للنظام
/// </summary>
public interface IRoleRepo
{
    Task<IEnumerable<RoleDto>> GetAllAsync(string? searchTerm = null);
    Task<RoleDto?> GetByIdAsync(string id);
    Task<RoleDto> CreateAsync(SaveRoleDto dto);
    Task<RoleDto?> UpdateAsync(string id, SaveRoleDto dto);
    Task<bool> DeleteAsync(string id);
}
