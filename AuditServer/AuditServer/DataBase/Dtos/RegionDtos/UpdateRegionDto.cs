namespace AuditServer.DataBase.Dtos.RegionDtos
{
    /// <summary>
    /// بيانات تعديل إقليم قائم
    /// </summary>
    public class UpdateRegionDto
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }
}
