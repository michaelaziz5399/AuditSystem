namespace AuditServer.DataBase.Dtos.ViolationDtos;

/// <summary>
/// بيانات نوع المخالفة للعرض والقوائم في الواجهة الأمامية
/// </summary>
public class ViolationDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsFinancial { get; set; }
    public bool IsBrokerRelated { get; set; }
    public bool IsActive { get; set; }
}
