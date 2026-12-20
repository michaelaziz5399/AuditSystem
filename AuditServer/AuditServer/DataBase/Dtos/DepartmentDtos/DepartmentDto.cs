namespace AuditServer.DataBase.Dtos.DepartmentDtos
{
    /// <summary>
    /// بيانات إدارة أو قسم فرعي للعرض مع معلومات الإدارة الأم وعدد التابعين
    /// </summary>
    public class DepartmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? ParentDepartmentId { get; set; }
        public string? ParentDepartmentName { get; set; }
        public int SubDepartmentsCount { get; set; }
        public int UsersCount { get; set; }
    }
}
