using AuditServer.DataBase.Enums;

namespace AuditServer.DataBase.Dtos.RegionalDirectiveDto
{
    /// <summary>
    /// بيانات مختصرة للتكليف الإقليمي تُستخدم في عرض القائمة العامة
    /// </summary>
    public class RegionalDirectiveSummaryDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int RegionId { get; set; }
        public string RegionName { get; set; } = string.Empty;
        public string RegionalManagerId { get; set; } = string.Empty;
        public string RegionalManagerName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DirectiveStatus Status { get; set; }
        public DateTime IssuedAt { get; set; }
        public int MissionsCount { get; set; }
    }
}
