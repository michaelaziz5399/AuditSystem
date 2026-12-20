using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditServer.DataBase.Entities
{
    // ==========================================
    // 2. جدول جرد الخزينة
    // ==========================================
    /// <summary>
    /// يختص بتسجيل أرصدة الخزينة الفعلية والدفترية وحساب العجز أو الزيادة أوتوماتيكياً
    /// </summary>
    public class TreasuryAudit
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MissionId { get; set; }
        public AuditMission Mission { get; set; } = null!;

        [Column(TypeName = "decimal(18,2)")]
        public decimal SystemBalance { get; set; } // الرصيد الدفتري (حسب السيستم)

        [Column(TypeName = "decimal(18,2)")]
        public decimal ActualBalance { get; set; } // الرصيد الفعلي الموجود بالخزينة

        // حساب تلقائي للعجز (-) أو الزيادة (+)
        [NotMapped]
        public decimal Difference => ActualBalance - SystemBalance;

        [MaxLength(500)]
        public string? Comment { get; set; } // ملاحظات لجنة الجرد على الخزينة

        [Required]
        public string CreatedByAuditorId { get; set; } = string.Empty; // مراجع الخزينة المسؤول عن الجرد
        public ApplicationUser CreatedByAuditor { get; set; } = null!;
    }
}
