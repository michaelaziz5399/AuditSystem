namespace AuditServer.DataBase.Dtos.ViolationDtos;

/// <summary>
/// بيانات إنشاء أو تعديل نوع مخالفة في دليل المخالفات
/// </summary>
public class SaveViolationDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsFinancial { get; set; }
    public bool IsBrokerRelated { get; set; }
    public bool IsActive { get; set; } = true;
}
