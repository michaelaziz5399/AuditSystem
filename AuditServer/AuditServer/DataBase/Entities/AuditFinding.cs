using AuditServer.DataBase.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditServer.DataBase.Entities
{
    // ==========================================
    // 1. جدول الزيارات والمخالفات الميدانية
    // ==========================================
    /// <summary>
    /// يختص بتسجيل مخالفات العملاء والميدان (أقساط متأخرة، موظفين، سماسرة، ومبالغ مالية)
    /// </summary>
    public class AuditFinding
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MissionId { get; set; }
        public AuditMission Mission { get; set; } = null!;

        [Required]
        public int MissionClientSampleId { get; set; } // العميل محل الفحص الميداني
        public MissionClientSample MissionClientSample { get; set; } = null!;

        public int? BrokerId { get; set; } // السمسار المرتبط بالمخالفة (إن وجد)
        public Broker? Broker { get; set; }

        public FindingSeverity Severity { get; set; } = FindingSeverity.Medium;
        public FindingStatus Status { get; set; } = FindingStatus.Draft;

        public int? OperationsOfficerId { get; set; } // أخصائي الحالة الأساسي المرتبط بالعميل
        public BranchOperationsOfficer? OperationsOfficer { get; set; }

        public int? AlternativeOperationsOfficerId { get; set; } // موظف بديل لو تم تحويل المخالفة عليه
        public BranchOperationsOfficer? AlternativeOperationsOfficer { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal FinancialImpact { get; set; } = 0; // الأثر المالي أو المبلغ المستحق

        [MaxLength(1000)]
        public string? Comment { get; set; } // تعليق المراجع الميداني

        [Required]
        public string CreatedByAuditorId { get; set; } = string.Empty; // المراجع الميداني الذي قام بالزيارة
        public ApplicationUser CreatedByAuditor { get; set; } = null!;

        public ICollection<AuditFindingViolation> FindingViolations { get; set; } = new HashSet<AuditFindingViolation>();
        public ICollection<AuditAttachment> Attachments { get; set; } = new HashSet<AuditAttachment>();
    }
}
