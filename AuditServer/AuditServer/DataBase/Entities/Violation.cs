using System.ComponentModel.DataAnnotations;

namespace AuditServer.DataBase.Entities;
/// <summary>
/// دليل وأنواع المخالفات الميدانية المعتمدة في النظام (مالية، إدارية، أو متعلقة بالسماسرة)
/// وتُستخدم لتصنيف المخالفات وتحديد الحقول الإضافية المطلوبة عند التسجيل مثل الأثر المالي أو اسم السمسار
/// </summary>
public class Violation
{
    public int Id { get; set; }
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty; // اسم المخالفة
    public string Description { get; set; } = string.Empty; // الوصف
    public bool IsFinancial { get; set; } // هل هي مخالفة مالية ليها فلوس؟
    public bool IsBrokerRelated { get; set; } // هل المخالفة متعلقة بسمسار (تتطلب اختيار سمسار)؟
    public bool IsActive { get; set; } = true;

    public ICollection<AuditFindingViolation> FindingViolations { get; set; } = new HashSet<AuditFindingViolation>();
}
