namespace AuditServer.DataBase.Dtos.DepartmentDtos
{
    /// <summary>
    /// بيانات إنشاء وتعديل إدارة رئيسية أو قسم فرعي جديد
    /// </summary>
    public class CreateDepartmentDto
    {
        public string Name { get; set; } = string.Empty;
        public int? ParentDepartmentId { get; set; }
    }
}
