using System.ComponentModel.DataAnnotations;

namespace AuditServer.DataBase.Entities
{
    // ==========================================
    // 4. الجداول الخاصة بإداري الفروع (Checklists)
    // ==========================================
    /// <summary>
    /// جدول ثابت يحمل بنود المراجعة الإدارية للفرع (HR، الرقابة، المالية، الـ IT)
    /// </summary>
    public class AdministrativeChecklistItem
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Department { get; set; } = string.Empty; // اسم القسم أو الإدارة (HR, الرقابة، المالية، تكنولوجيا المعلومات)

        [Required, MaxLength(250)]
        public string ItemName { get; set; } = string.Empty;    // نص بند المراجعة كما ورد في النموذج الورقي
    }
}
