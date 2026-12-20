using AuditServer.DataBase.Dtos.AttendanceDtos;

namespace AuditServer.Services.AttendanceServices;

/// <summary>
/// واجهة خدمة تسجيل ومتابعة الحضور والإذن اليومي للمراجعين
/// </summary>
public interface IAttendanceRepo
{
    /// <summary>
    /// تسجيل حضور أو إذن للمراجع الحالي بعد التحقق من الفرع والنطاق الجغرافي (بحد أقصى 200 متر)
    /// </summary>
    Task<DailyAttendanceDto> RecordAsync(string currentUserId, RecordAttendanceDto dto);

    /// <summary>
    /// جلب سجلات الحضور اليومي مع مراعاة صلاحية المستخدم الحالي والفلاتر المطلوبة
    /// </summary>
    Task<IEnumerable<DailyAttendanceDto>> GetAllAsync(
        string currentUserId,
        DateTime? date = null,
        int? year = null,
        int? month = null,
        int? branchId = null,
        string? auditorId = null);
}
