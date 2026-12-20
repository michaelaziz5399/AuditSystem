namespace AuditServer.DataBase.Dtos.AuditorDtos
{
    /// <summary>
    /// معاملات البحث والتصفية الموحدة للمراجعين
    /// </summary>
    public class AuditorFilterDto
    {
        public string? SearchTerm { get; set; }
        public string? RoleName { get; set; }
        public int? RegionId { get; set; }
        public bool IncludeDelegated { get; set; } = true;
        public int? MissionId { get; set; }
        public bool? IsActive { get; set; } = true;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
