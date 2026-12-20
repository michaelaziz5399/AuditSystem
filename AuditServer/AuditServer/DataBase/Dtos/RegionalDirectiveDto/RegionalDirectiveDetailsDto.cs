using AuditServer.DataBase.Dtos.AuditMissionDtos;

namespace AuditServer.DataBase.Dtos.RegionalDirectiveDto
{
    /// <summary>
    /// بيانات تفصيلية للتكليف الإقليمي متضمنة ملخص المهمات الفرعية التابعة له
    /// </summary>
    public class RegionalDirectiveDetailsDto : RegionalDirectiveSummaryDto
    {
        public string Description { get; set; } = string.Empty;
        public List<AuditMissionSummaryDto> Missions { get; set; } = new();
    }
}
