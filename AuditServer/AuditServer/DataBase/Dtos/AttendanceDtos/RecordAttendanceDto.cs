using AuditServer.DataBase.Enums;

namespace AuditServer.DataBase.Dtos.AttendanceDtos;

/// <summary>
/// بيانات تسجيل الحضور أو الإذن القادمة من العميل
/// </summary>
public class RecordAttendanceDto
{
    public int BranchId { get; set; }
    public AttendanceType Type { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
}
