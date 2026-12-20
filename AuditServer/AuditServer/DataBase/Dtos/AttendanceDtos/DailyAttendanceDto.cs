using AuditServer.DataBase.Enums;

namespace AuditServer.DataBase.Dtos.AttendanceDtos;

/// <summary>
/// بيانات سجل الحضور أو الإذن للعرض
/// </summary>
public class DailyAttendanceDto
{
    public int Id { get; set; }
    public string AuditorId { get; set; } = string.Empty;
    public string AuditorName { get; set; } = string.Empty;
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string BranchCode { get; set; } = string.Empty;
    public AttendanceType Type { get; set; }
    public DateTime AttendanceDate { get; set; }
    public DateTime RecordedAt { get; set; }
}
