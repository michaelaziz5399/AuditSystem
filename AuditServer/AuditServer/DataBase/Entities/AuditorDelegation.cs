using AuditServer.DataBase.Enums;
using System.ComponentModel.DataAnnotations;

namespace AuditServer.DataBase.Entities;

/// <summary>
/// الانتدابات المؤقتة للمراجعين للعمل ودعم الأقاليم الأخرى
/// </summary>
public class AuditorDelegation
{
    [Key]
    public int Id { get; set; }

    // المراجع المنتدَب (اللي هيروح يساعد في الإقليم التاني)
    [Required]
    public string DelegateeId { get; set; } = string.Empty;
    public ApplicationUser Delegatee { get; set; } = null!;

    // الإقليم المنتدَب إليه (الإقليم اللي رايح يساعد فيه)
    public int TargetRegionId { get; set; }
    public Region TargetRegion { get; set; } = null!;

    // المسؤول الذي أصدر/وافق على الانتداب (اختياري أو إجباري حسب نظامك)
    [Required]
    public string DelegatorId { get; set; } = string.Empty;
    public ApplicationUser Delegator { get; set; } = null!;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public DelegationStatus Status { get; set; } = DelegationStatus.Pending;
    public string Reason { get; set; } = string.Empty;
}
