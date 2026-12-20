namespace AuditServer.DataBase.Dtos.GovernorateDtos
{
    /// <summary>
    /// بيانات محافظة للعرض شاملاً الإقليم التابع له وعدد الفروع
    /// </summary>
    public class GovernorateDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int RegionId { get; set; }
        public string RegionName { get; set; } = string.Empty;
        public int BranchesCount { get; set; }
    }
}
