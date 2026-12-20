using System.ComponentModel.DataAnnotations;

namespace AuditServer.DataBase.Entities
{
    public class AuditFindingViolation
    {
        [Required]
        public int AuditFindingId { get; set; }
        public AuditFinding AuditFinding { get; set; } = null!;

        [Required]
        public int ViolationId { get; set; }
        public Violation Violation { get; set; } = null!;
    }
}