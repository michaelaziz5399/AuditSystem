namespace AuditServer.DataBase.Dtos.ViolationDtos;

/// <summary>
/// بند ملخص لمخالفة واحدة في التقرير النهائي للمهمة داخل فرعها
/// </summary>
public class MissionBranchViolationCountDto
{
    public int ViolationId { get; set; }
    public string ViolationName { get; set; } = string.Empty;
    public bool IsFinancial { get; set; }
    public bool IsBrokerRelated { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int Count { get; set; }

    /// <summary>
    /// إجمالي الأثر المالي المسجل على المخالفات التي تتضمن هذا النوع في المهمة
    /// </summary>
    public decimal TotalFinancialImpact { get; set; }
}