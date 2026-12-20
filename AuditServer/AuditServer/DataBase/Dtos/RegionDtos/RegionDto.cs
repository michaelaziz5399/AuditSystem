namespace AuditServer.DataBase.Dtos.RegionDtos
{
    /// <summary>
    /// بيانات إقليم مختصرة أو للعرض في القوائم
    /// </summary>
    public class RegionDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public int GovernoratesCount { get; set; }
        public int DirectivesCount { get; set; }
    }
}
