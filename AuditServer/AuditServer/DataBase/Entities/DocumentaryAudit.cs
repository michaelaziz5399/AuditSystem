using System.ComponentModel.DataAnnotations;

namespace AuditServer.DataBase.Entities
{
    // ==========================================
    // 3. جدول الفحص المستندي لملفات العملاء
    // ==========================================
    /// <summary>
    /// يختص بمراجعة المستندات والعقود والشيكات والملفات الخاصة بكل عميل في عينة الفحص
    /// </summary>
    public class DocumentaryAudit
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MissionId { get; set; }
        public AuditMission Mission { get; set; } = null!;

        [Required]
        public int MissionClientSampleId { get; set; } // العميل المرتبط بفحص الملف
        public MissionClientSample MissionClientSample { get; set; } = null!;

        // --- بنود الفحص المستندي الواردة في نموذج العمل ---

        public bool IsApplicationFormComplete { get; set; } = true; // استمارة طلب السحب (اكتمال البيانات)
        [MaxLength(300)]
        public string? ApplicationFormComment { get; set; }

        public bool AreIdentityDocumentsValid { get; set; } = true; // مستندات السحب (رقم قومي، إيجار، مرافق، و KYC)
        [MaxLength(300)]
        public string? IdentityDocumentsComment { get; set; }

        public bool AreContractsValid { get; set; } = true; // العقود ووثائق الائتمان وتوقيع مدير الفرع
        [MaxLength(300)]
        public string? ContractsComment { get; set; }

        public bool ArePromissoryNotesValid { get; set; } = true; // السندات والشيكات البريدية وسندات الأمر
        [MaxLength(300)]
        public string? PromissoryNotesComment { get; set; }

        public bool IsCreditVerificationValid { get; set; } = true; // التحقق الائتماني (الاستعلام، السلالات، OTP)
        [MaxLength(300)]
        public string? CreditVerificationComment { get; set; }

        public bool IsCreditStudyLogical { get; set; } = true; // دراسة الائتمان ومنطقيتها والملاءة المالية
        [MaxLength(300)]
        public string? CreditStudyComment { get; set; }

        public bool IsControlVisitReportValid { get; set; } = true; // تقارير زيارة الرقابة وتوقيعات الزبائن
        [MaxLength(300)]
        public string? ControlVisitReportComment { get; set; }

        [MaxLength(500)]
        public string? GeneralComment { get; set; } // ملاحظات عامة على الملف المستندي

        [Required]
        public string CreatedByAuditorId { get; set; } = string.Empty; // المراجع المستندي المسؤول عن فحص الملف
        public ApplicationUser CreatedByAuditor { get; set; } = null!;
    }
}
