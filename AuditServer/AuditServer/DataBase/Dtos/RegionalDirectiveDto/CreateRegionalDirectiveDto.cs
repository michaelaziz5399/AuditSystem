using AuditServer.DataBase.Enums;

namespace AuditServer.DataBase.Dtos.RegionalDirectiveDto
{
    /// <summary>
    /// بيانات إنشاء تكليف إقليمي جديد
    /// </summary>
    public class CreateRegionalDirectiveDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int RegionId { get; set; }

        /// <summary>
        /// اختياري: إذا لم يُرسل، يمكن تحديد المدير الإقليمي تلقائياً حسب الإقليم أو تمريره صراحة عند الانتداب
        /// </summary>
        public string? RegionalManagerId { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DirectiveStatus Status { get; set; } = DirectiveStatus.Draft;
    }
}
