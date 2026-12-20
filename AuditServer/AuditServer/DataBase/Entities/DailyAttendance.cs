using AuditServer.DataBase.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditServer.DataBase.Entities;

/// <summary>
/// سجل الحضور أو الإذن اليومي للمراجع في فرع محدد (بدون انصراف أو تتبع أو ربط بمهمة)
/// </summary>
public class DailyAttendance
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string AuditorId { get; set; } = string.Empty;
    public ApplicationUser Auditor { get; set; } = null!;

    public int BranchId { get; set; }
    public Branch Branch { get; set; } = null!;

    public AttendanceType Type { get; set; } = AttendanceType.Attendance;

    public DateTime AttendanceDate { get; set; } = DateTime.UtcNow.Date;
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "decimal(18,8)")]
    public decimal Latitude { get; set; }

    [Column(TypeName = "decimal(18,8)")]
    public decimal Longitude { get; set; }
}
