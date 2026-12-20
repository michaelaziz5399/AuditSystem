using System.ComponentModel.DataAnnotations;

namespace AuditServer.DataBase.Entities
{
    /// <summary>
    /// جدول يسجل إجابات وملاحظات المراجع على بنود المراجعة الإدارية لكل مهمة فرع
    /// </summary>
    public class MissionAdministrativeAudit
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MissionId { get; set; }
        public AuditMission Mission { get; set; } = null!;

        [Required]
        public int ChecklistItemId { get; set; }
        public AdministrativeChecklistItem ChecklistItem { get; set; } = null!;

        public bool IsVerified { get; set; } = true; // حالة البند: (true = متحقق / سليم، false = غير متحقق / به مخالفة)

        [MaxLength(500)]
        public string? Comment { get; set; } // ملاحظات المراجع الإداري على هذا البند بالتحديد

        [Required]
        public string CreatedByAuditorId { get; set; } = string.Empty; // المراجع الإداري المسؤول
        public ApplicationUser CreatedByAuditor { get; set; } = null!;
    }
}
