using System.ComponentModel.DataAnnotations;

namespace AuditServer.DataBase.Entities
{
    /// <summary>
    /// جدول مركزي لإدارة جميع مرفقات المهمة (محاضر الجرد، التوقيعات، صور الزيارات، المستندات)
    /// </summary>
    public class AuditAttachment
    {
        [Key]
        public int Id { get; set; }

        // المرفق يتبع أي مهمة؟ (إجباري)
        [Required]
        public int MissionId { get; set; }
        public AuditMission Mission { get; set; } = null!;

        // (اختياري) لو المرفق يخص مخالفة معينة لعميل معين
        public int? AuditFindingId { get; set; }
        public AuditFinding? AuditFinding { get; set; }

        // تصنيف المرفق عشان نعرف هو رايح فين في التقرير (مثلا: TreasuryMinutes, AdministrativeReport, FieldVisitPhoto, General)
        [Required, MaxLength(50)]
        public string AttachmentType { get; set; } = "General";

        [Required, MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        public string FilePath { get; set; } = string.Empty;

        [MaxLength(100)]
        public string ContentType { get; set; } = string.Empty;

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        // المراجع أو المدير الذي قام بالرفع
        [Required]
        public string UploadedByUserId { get; set; } = string.Empty;
        public ApplicationUser UploadedByUser { get; set; } = null!;
    }
}
