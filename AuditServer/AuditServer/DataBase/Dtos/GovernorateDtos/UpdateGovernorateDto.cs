namespace AuditServer.DataBase.Dtos.GovernorateDtos
{
    /// <summary>
    /// بيانات تعديل محافظة قائمة
    /// </summary>
    public class UpdateGovernorateDto
    {
        public string Name { get; set; } = string.Empty;
        public int RegionId { get; set; }
    }
}
