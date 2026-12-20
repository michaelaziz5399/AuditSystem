namespace AuditServer.DataBase.Dtos.GovernorateDtos
{
    /// <summary>
    /// بيانات إنشاء محافظة جديدة
    /// </summary>
    public class CreateGovernorateDto
    {
        public string Name { get; set; } = string.Empty;
        public int RegionId { get; set; }
    }
}
