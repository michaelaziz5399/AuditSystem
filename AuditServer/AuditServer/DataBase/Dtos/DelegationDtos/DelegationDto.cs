using AuditServer.DataBase.Enums;

namespace AuditServer.DataBase.Dtos.DelegationDtos;

/// <summary>
/// بيانات الانتداب للعرض مع الحالة الفعلية المحسوبة حسب التاريخ الحالي
/// </summary>
public class DelegationDto
{
    public int Id { get; set; }
    public string DelegateeId { get; set; } = string.Empty;
    public string DelegateeName { get; set; } = string.Empty;
    public int TargetRegionId { get; set; }
    public string TargetRegionName { get; set; } = string.Empty;
    public string DelegatorId { get; set; } = string.Empty;
    public string DelegatorName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DelegationStatus Status { get; set; }
    public string Reason { get; set; } = string.Empty;
}
