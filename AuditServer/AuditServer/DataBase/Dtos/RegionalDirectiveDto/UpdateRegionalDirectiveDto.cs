using AuditServer.DataBase.Enums;

namespace AuditServer.DataBase.Dtos.RegionalDirectiveDto
{
    /// <summary>
    /// بيانات تعديل تكليف إقليمي قائم
    /// </summary>
    public class UpdateRegionalDirectiveDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string RegionalManagerId { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DirectiveStatus Status { get; set; }
    }
}
