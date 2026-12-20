namespace AuditServer.DataBase.Dtos.BranchDtos
{
    /// <summary>
    /// بيانات تعديل فرع قائم
    /// </summary>
    public class UpdateBranchDto
    {
        public string Name { get; set; } = string.Empty;
        public string BranchCode { get; set; } = string.Empty;
        public int GovernorateId { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public double AllowedRadiusInMeters { get; set; }
    }
}
