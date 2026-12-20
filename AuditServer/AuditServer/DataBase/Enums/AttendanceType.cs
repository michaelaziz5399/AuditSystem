namespace AuditServer.DataBase.Enums;

/// <summary>
/// نوع تسجيل الحضور اليومي للمراجع
/// </summary>
public enum AttendanceType
{
    /// <summary>
    /// تسجيل حضور فعلي في الفرع
    /// </summary>
    Attendance = 1,

    /// <summary>
    /// تسجيل إذن مرتبط بالفرع
    /// </summary>
    Permission = 2
}
