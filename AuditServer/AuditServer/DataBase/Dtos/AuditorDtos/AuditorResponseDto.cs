namespace AuditServer.DataBase.Dtos.AuditorDtos
{
    /// <summary>
    /// بيانات المراجع المختصرة مع توضيح حالة الانتداب للإقليم المطلوب
    /// </summary>
    public class AuditorResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public decimal Kpi { get; set; }
        public bool IsActive { get; set; }
        public List<string> Regions { get; set; } = new();

        // توضيح هل المراجع منتدب حالياً للإقليم المطلوب أم أساسي فيه
        public bool IsDelegated { get; set; }
        public string? DelegatedFrom { get; set; }
    }
}
