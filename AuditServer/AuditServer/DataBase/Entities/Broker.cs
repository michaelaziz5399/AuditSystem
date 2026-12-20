using System.ComponentModel.DataAnnotations;

namespace AuditServer.DataBase.Entities;

public class Broker
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty; // اسم السمسار

    // لو السمسار مرتبط بفرع معين
    public int? BranchId { get; set; }
    public Branch? Branch { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation Property: المخالفات المرتبطة بهذا السمسار (تقاسم قروض، عمولات مخالفة، إلخ)
    public ICollection<AuditFinding> Findings { get; set; } = new HashSet<AuditFinding>();
}
