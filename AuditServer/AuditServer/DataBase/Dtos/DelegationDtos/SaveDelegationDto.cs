namespace AuditServer.DataBase.Dtos.DelegationDtos;

/// <summary>
/// بيانات إنشاء أو تعديل انتداب مؤقت لمراجع لدعم إقليم آخر
/// </summary>
public class SaveDelegationDto
{
    public string DelegateeId { get; set; } = string.Empty;
    public int TargetRegionId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Reason { get; set; } = string.Empty;
}
