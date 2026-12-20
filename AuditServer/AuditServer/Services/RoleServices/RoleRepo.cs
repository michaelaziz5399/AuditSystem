using AuditServer.DataBase.DBContext;
using AuditServer.DataBase.Dtos.RoleDtos;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuditServer.Services.RoleServices;

/// <summary>
/// تنفيذ خدمة الأدوار باستخدام RoleManager و IdentityDbContext مع استعلامات مجمّعة سريعة
/// </summary>
public class RoleRepo(
    AppDbContext _context,
    RoleManager<IdentityRole> _roleManager,
    IMapper _mapper) : IRoleRepo
{
    private static readonly HashSet<string> ProtectedRoles = new(StringComparer.OrdinalIgnoreCase)
    {
        "Admin",
        "AuditManager",
        "SubDepartmentManager"
    };

    /// <summary>
    /// جلب جميع الأدوار مع عدد المستخدمين لكل دور في استعلامين خفيفين فقط
    /// </summary>
    public async Task<IEnumerable<RoleDto>> GetAllAsync(string? searchTerm = null)
    {
        var rolesQuery = _roleManager.Roles.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            string term = searchTerm.Trim();
            rolesQuery = rolesQuery.Where(r => r.Name != null && r.Name.Contains(term));
        }

        var roles = await rolesQuery
            .OrderBy(r => r.Name)
            .ProjectTo<RoleDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        if (roles.Count == 0)
            return roles;

        var roleIds = roles.Select(r => r.Id).ToList();

        var countsByRoleId = await _context.UserRoles
            .AsNoTracking()
            .Where(ur => roleIds.Contains(ur.RoleId))
            .GroupBy(ur => ur.RoleId)
            .Select(g => new { RoleId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.RoleId, x => x.Count);

        foreach (var role in roles)
        {
            role.UsersCount = countsByRoleId.GetValueOrDefault(role.Id, 0);
        }

        return roles;
    }

    /// <summary>
    /// جلب بيانات دور محدد حسب المعرف
    /// </summary>
    public async Task<RoleDto?> GetByIdAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;

        var role = await _roleManager.Roles
            .AsNoTracking()
            .Where(r => r.Id == id)
            .ProjectTo<RoleDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        if (role == null)
            return null;

        role.UsersCount = await _context.UserRoles
            .AsNoTracking()
            .CountAsync(ur => ur.RoleId == id);

        return role;
    }

    /// <summary>
    /// إنشاء دور جديد بعد التحقق من صحة الاسم وعدم وجود تكرار
    /// </summary>
    public async Task<RoleDto> CreateAsync(SaveRoleDto dto)
    {
        string cleanName = NormalizeAndValidateRoleName(dto.Name);
        await EnsureRoleNameIsUniqueAsync(cleanName);

        var role = _mapper.Map<IdentityRole>(dto);
        role.Name = cleanName;

        var result = await _roleManager.CreateAsync(role);
        EnsureIdentitySucceeded(result, "تعذر إنشاء الدور الوظيفي.");

        return (await GetByIdAsync(role.Id))!;
    }

    /// <summary>
    /// تعديل اسم دور قائم مع منع تعديل الأدوار النظامية الأساسية
    /// </summary>
    public async Task<RoleDto?> UpdateAsync(string id, SaveRoleDto dto)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;

        string cleanName = NormalizeAndValidateRoleName(dto.Name);

        var role = await _roleManager.FindByIdAsync(id);
        if (role == null)
            return null;

        EnsureNotProtectedRole(role.Name, "تعديل");
        await EnsureRoleNameIsUniqueAsync(cleanName, excludeRoleId: id);

        role.Name = cleanName;
        role.NormalizedName = _roleManager.NormalizeKey(cleanName);

        var result = await _roleManager.UpdateAsync(role);
        EnsureIdentitySucceeded(result, "تعذر تحديث بيانات الدور الوظيفي.");

        return await GetByIdAsync(id);
    }

    /// <summary>
    /// حذف دور غير مستخدم وغير محمي نظامياً
    /// </summary>
    public async Task<bool> DeleteAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return false;

        var role = await _roleManager.FindByIdAsync(id);
        if (role == null)
            return false;

        EnsureNotProtectedRole(role.Name, "حذف");

        bool hasAssignedUsers = await _context.UserRoles
            .AsNoTracking()
            .AnyAsync(ur => ur.RoleId == id);

        if (hasAssignedUsers)
            throw new InvalidOperationException("لا يمكن حذف الدور لارتباطه بمستخدمين قائمين.");

        var result = await _roleManager.DeleteAsync(role);
        EnsureIdentitySucceeded(result, "تعذر حذف الدور الوظيفي.");

        return true;
    }

    /// <summary>
    /// تهذيب اسم الدور والتحقق من صلاحيته وطوله
    /// </summary>
    private static string NormalizeAndValidateRoleName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("اسم الدور مطلوب.");

        string trimmed = name.Trim();
        if (trimmed.Length > 100)
            throw new ArgumentException("اسم الدور يجب ألا يتجاوز 100 حرف.");

        return trimmed;
    }

    /// <summary>
    /// منع التعديل أو الحذف على الأدوار النظامية المحمية
    /// </summary>
    private static void EnsureNotProtectedRole(string? roleName, string actionName)
    {
        if (!string.IsNullOrWhiteSpace(roleName) && ProtectedRoles.Contains(roleName))
            throw new InvalidOperationException($"لا يُسمح بـ {actionName} الدور النظامي المحمي '{roleName}'.");
    }

    /// <summary>
    /// التحقق من عدم تكرار اسم الدور باستخدام NormalizedName
    /// </summary>
    private async Task EnsureRoleNameIsUniqueAsync(string roleName, string? excludeRoleId = null)
    {
        string normalized = _roleManager.NormalizeKey(roleName);

        bool exists = await _roleManager.Roles
            .AsNoTracking()
            .AnyAsync(r => r.NormalizedName == normalized &&
                           (excludeRoleId == null || r.Id != excludeRoleId));

        if (exists)
            throw new InvalidOperationException("اسم الدور موجود بالفعل.");
    }

    /// <summary>
    /// التحقق من نجاح عمليات Identity وتجميع رسائل الأخطاء عند الفشل
    /// </summary>
    private static void EnsureIdentitySucceeded(IdentityResult result, string fallbackMessage)
    {
        if (result.Succeeded)
            return;

        string errors = string.Join("، ", result.Errors.Select(e => e.Description));
        throw new InvalidOperationException(string.IsNullOrWhiteSpace(errors) ? fallbackMessage : errors);
    }
}
