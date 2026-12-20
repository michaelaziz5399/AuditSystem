namespace AuditServer.DataBase.Dtos.RegionDtos
{
    /// <summary>
    /// بيانات إنشاء إقليم جديد
    /// </summary>
    public class CreateRegionDto
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }
}
