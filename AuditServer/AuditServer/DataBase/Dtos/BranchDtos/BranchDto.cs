namespace AuditServer.DataBase.Dtos.BranchDtos
{
    /// <summary>
    /// بيانات فرع للعرض شاملاً المحافظة والإقليم وإحداثيات الـ Geofencing
    /// </summary>
    public class BranchDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string BranchCode { get; set; } = string.Empty;
        public int GovernorateId { get; set; }
        public string GovernorateName { get; set; } = string.Empty;
        public int RegionId { get; set; }
        public string RegionName { get; set; } = string.Empty;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public double AllowedRadiusInMeters { get; set; }
    }
}
