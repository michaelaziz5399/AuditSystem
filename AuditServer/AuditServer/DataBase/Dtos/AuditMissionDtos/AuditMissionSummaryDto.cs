using AuditServer.DataBase.Enums;

namespace AuditServer.DataBase.Dtos.AuditMissionDtos
{
    /// <summary>
    /// بيانات مختصرة للمهمة الميدانية الفرعية داخل تفاصيل التكليف الإقليمي
    /// </summary>
    public class AuditMissionSummaryDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public MissionType Type { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public AuditMissionStatus Status { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
