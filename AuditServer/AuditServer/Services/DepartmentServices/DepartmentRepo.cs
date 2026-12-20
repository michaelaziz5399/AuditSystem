using AuditServer.DataBase.DBContext;
using AuditServer.DataBase.Dtos.DepartmentDtos;
using AuditServer.DataBase.Entities;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace AuditServer.Services.DepartmentServices;

public class DepartmentRepo(AppDbContext _context , IMapper _mapper):IDepartmentRepo
{
    /// <summary>
    /// جلب قائمة الإدارات أو الأقسام الفرعية بسرعة ودون تتبع للكيانات
    /// </summary>
    public async Task<IEnumerable<DepartmentDto>> GetAllAsync(
        int? parentDepartmentId = null,
        bool onlyRootDepartments = false,
        string? searchTerm = null)
    {
        var query = _context.Set<Department>().AsNoTracking().AsQueryable();

        if (onlyRootDepartments)
        {
            query = query.Where(d => d.ParentDepartmentId == null);
        }
        else if (parentDepartmentId.HasValue)
        {
            query = query.Where(d => d.ParentDepartmentId == parentDepartmentId.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            string term = searchTerm.Trim();
            query = query.Where(d => d.Name.Contains(term));
        }

        return await query
            .OrderBy(d => d.Name)
            .ProjectTo<DepartmentDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    /// <summary>
    /// جلب بيانات إدارة محددة حسب المعرف
    /// </summary>
    public async Task<DepartmentDto?> GetByIdAsync(int id)
    {
        return await _context.Set<Department>()
            .AsNoTracking()
            .Where(d => d.Id == id)
            .ProjectTo<DepartmentDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// إنشاء إدارة جديدة والتحقق من وجود الإدارة الأم وعدم تكرار الاسم ضمن نفس المستوى
    /// </summary>
    public async Task<DepartmentDto> CreateAsync(CreateDepartmentDto dto)
    {
        string cleanName = ValidateAndNormalizeName(dto.Name);

        if (dto.ParentDepartmentId.HasValue)
        {
            bool parentExists = await _context.Set<Department>()
                .AsNoTracking()
                .AnyAsync(d => d.Id == dto.ParentDepartmentId.Value);

            if (!parentExists)
                throw new KeyNotFoundException("الإدارة الأم المحددة غير موجودة.");
        }

        bool duplicateNameInScope = await _context.Set<Department>()
            .AsNoTracking()
            .AnyAsync(d => d.Name == cleanName && d.ParentDepartmentId == dto.ParentDepartmentId);

        if (duplicateNameInScope)
            throw new InvalidOperationException("يوجد إدارة أو قسم بهذا الاسم بالفعل ضمن نفس المستوى.");

        var entity = _mapper.Map<Department>(dto);
        entity.Name = cleanName;

        _context.Set<Department>().Add(entity);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(entity.Id))!;
    }

    /// <summary>
    /// تحديث إدارة قائمة ومنع ربطها بنفسها أو بأحد فروعها الفرعية
    /// </summary>
    public async Task<DepartmentDto?> UpdateAsync(int id, CreateDepartmentDto dto)
    {
        string cleanName = ValidateAndNormalizeName(dto.Name);

        var entity = await _context.Set<Department>()
            .FirstOrDefaultAsync(d => d.Id == id);

        if (entity == null)
            return null;

        if (dto.ParentDepartmentId.HasValue)
        {
            if (dto.ParentDepartmentId.Value == id)
                throw new InvalidOperationException("لا يمكن جعل الإدارة تابعة لنفسها.");

            bool parentExists = await _context.Set<Department>()
                .AsNoTracking()
                .AnyAsync(d => d.Id == dto.ParentDepartmentId.Value);

            if (!parentExists)
                throw new KeyNotFoundException("الإدارة الأم المحددة غير موجودة.");

            // منع حدوث دورة شجرية (Cycle) بالصعود من ParentDepartmentId حتى الجذر
            int? currentParentId = dto.ParentDepartmentId.Value;
            var visitedIds = new HashSet<int> { id };

            while (currentParentId.HasValue)
            {
                if (!visitedIds.Add(currentParentId.Value))
                    throw new InvalidOperationException("لا يمكن ربط الإدارة بقسم فرعي تابع لها مما يسبب حلقة شجرية.");

                currentParentId = await _context.Set<Department>()
                    .AsNoTracking()
                    .Where(d => d.Id == currentParentId.Value)
                    .Select(d => d.ParentDepartmentId)
                    .FirstOrDefaultAsync();
            }
        }

        bool duplicateNameInScope = await _context.Set<Department>()
            .AsNoTracking()
            .AnyAsync(d => d.Id != id &&
                           d.Name == cleanName &&
                           d.ParentDepartmentId == dto.ParentDepartmentId);

        if (duplicateNameInScope)
            throw new InvalidOperationException("يوجد إدارة أو قسم بهذا الاسم بالفعل ضمن نفس المستوى.");

        entity.Name = cleanName;
        entity.ParentDepartmentId = dto.ParentDepartmentId;

        await _context.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    /// <summary>
    /// حذف إدارة إذا لم يكن لها أقسام فرعية أو مستخدمون مرتبطون بها
    /// </summary>
    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Set<Department>()
            .FirstOrDefaultAsync(d => d.Id == id);

        if (entity == null)
            return false;

        bool hasDependencies = await _context.Set<Department>()
                                   .AsNoTracking()
                                   .AnyAsync(d => d.ParentDepartmentId == id)
                               || await _context.Users
                                   .AsNoTracking()
                                   .AnyAsync(u => u.DepartmentId == id);

        if (hasDependencies)
            throw new InvalidOperationException("لا يمكن حذف الإدارة لارتباطها بأقسام فرعية أو مستخدمين.");

        _context.Set<Department>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// التحقق من صحة اسم الإدارة وتهذيبه وتوافقه مع الحد الأقصى للطول
    /// </summary>
    private static string ValidateAndNormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("اسم الإدارة مطلوب.");

        string trimmed = name.Trim();
        if (trimmed.Length > 100)
            throw new ArgumentException("اسم الإدارة يجب ألا يتجاوز 100 حرف.");

        return trimmed;
    }
}
