namespace AuditServer.DataBase.Dtos.RoleDtos;

/// <summary>
/// بيانات الدور الوظيفي للعرض شاملاً عدد المستخدمين المرتبطين به
/// </summary>
public class RoleDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int UsersCount { get; set; }
}
