using AuditServer.DataBase.Dtos.DepartmentDtos;

namespace AuditServer.Services.DepartmentServices;

/// <summary>
/// واجهة خدمة إدارة الإدارات الرئيسية والأقسام الفرعية
/// </summary>
public interface IDepartmentRepo
{
    /// <summary>
    /// جلب الإدارات مع إمكانية التصفية حسب الإدارة الأم أو البحث بالاسم أو جلب الجذور فقط
    /// </summary>
    Task<IEnumerable<DepartmentDto>> GetAllAsync(
        int? parentDepartmentId = null,
        bool onlyRootDepartments = false,
        string? searchTerm = null);

    /// <summary>
    /// جلب بيانات إدارة أو قسم فرعي محدد حسب المعرف
    /// </summary>
    Task<DepartmentDto?> GetByIdAsync(int id);

    /// <summary>
    /// إنشاء إدارة أو قسم فرعي جديد بعد التحقق من صحة الاسم والإدارة الأم
    /// </summary>
    Task<DepartmentDto> CreateAsync(CreateDepartmentDto dto);

    /// <summary>
    /// تحديث بيانات إدارة أو قسم فرعي مع منع الحلقات الشجرية
    /// </summary>
    Task<DepartmentDto?> UpdateAsync(int id, CreateDepartmentDto dto);

    /// <summary>
    /// حذف إدارة أو قسم فرعي إذا لم يكن مرتبطاً بأقسام فرعية أو مستخدمين
    /// </summary>
    Task<bool> DeleteAsync(int id);
}
