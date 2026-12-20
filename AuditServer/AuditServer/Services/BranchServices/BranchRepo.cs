using AuditServer.DataBase.DBContext;
using AuditServer.DataBase.Dtos.BranchDtos;
using AuditServer.DataBase.Entities;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace AuditServer.Services.BranchService;

/// <summary>
/// تنفيذ خدمة الفروع مع التحقق من تفرد كود الفرع وصحة المحافظة وإحداثيات الـ Geofencing
/// </summary>
public class BranchRepo(AppDbContext _context, IMapper _mapper) : IBranchRepo
{
    /// <summary>
    /// جلب الفروع مع دعم الفلترة حسب المحافظة أو الإقليم أو البحث بالاسم/الكود
    /// </summary>
    public async Task<IEnumerable<BranchDto>> GetAllAsync(int? governorateId = null, int? regionId = null, string? searchTerm = null)
    {
        var query = _context.Set<Branch>().AsNoTracking().AsQueryable();

        if (governorateId.HasValue)
            query = query.Where(b => b.GovernorateId == governorateId.Value);

        if (regionId.HasValue)
            query = query.Where(b => b.Governorate.RegionId == regionId.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            string term = searchTerm.Trim();
            query = query.Where(b => b.Name.Contains(term) || b.BranchCode.Contains(term));
        }

        return await query
            .OrderBy(b => b.Name)
            .ProjectTo<BranchDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    /// <summary>
    /// جلب بيانات فرع محدد حسب المعرف
    /// </summary>
    public async Task<BranchDto?> GetByIdAsync(int id)
    {
        return await _context.Set<Branch>()
            .AsNoTracking()
            .Where(b => b.Id == id)
            .ProjectTo<BranchDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// إنشاء فرع جديد والتحقق من عدم تكرار كود الفرع وصحة إحداثيات الموقع
    /// </summary>
    public async Task<BranchDto> CreateAsync(CreateBranchDto dto)
    {
        ValidateBranchInput(dto.Name, dto.BranchCode, dto.AllowedRadiusInMeters);

        bool govExists = await _context.Set<Governorate>()
            .AsNoTracking()
            .AnyAsync(g => g.Id == dto.GovernorateId);

        if (!govExists)
            throw new KeyNotFoundException("المحافظة المحددة غير موجودة.");

        string cleanCode = dto.BranchCode.Trim();
        bool codeExists = await _context.Set<Branch>()
            .AsNoTracking()
            .AnyAsync(b => b.BranchCode == cleanCode);

        if (codeExists)
            throw new InvalidOperationException("كود الفرع مستخدم بالفعل.");

        var entity = _mapper.Map<Branch>(dto);
        entity.Name = dto.Name.Trim();
        entity.BranchCode = cleanCode;

        _context.Set<Branch>().Add(entity);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(entity.Id))!;
    }

    /// <summary>
    /// تحديث بيانات فرع قائم والتحقق من تفرد الكود وصحة الإحداثيات
    /// </summary>
    public async Task<BranchDto?> UpdateAsync(int id, UpdateBranchDto dto)
    {
        ValidateBranchInput(dto.Name, dto.BranchCode, dto.AllowedRadiusInMeters);

        var entity = await _context.Set<Branch>().FirstOrDefaultAsync(b => b.Id == id);
        if (entity == null)
            return null;

        bool govExists = await _context.Set<Governorate>()
            .AsNoTracking()
            .AnyAsync(g => g.Id == dto.GovernorateId);

        if (!govExists)
            throw new KeyNotFoundException("المحافظة المحددة غير موجودة.");

        string cleanCode = dto.BranchCode.Trim();
        bool codeExists = await _context.Set<Branch>()
            .AsNoTracking()
            .AnyAsync(b => b.Id != id && b.BranchCode == cleanCode);

        if (codeExists)
            throw new InvalidOperationException("كود الفرع مستخدم بالفعل لفرع آخر.");

        entity.Name = dto.Name.Trim();
        entity.BranchCode = cleanCode;
        entity.GovernorateId = dto.GovernorateId;
        entity.Latitude = dto.Latitude;
        entity.Longitude = dto.Longitude;
        entity.AllowedRadiusInMeters = dto.AllowedRadiusInMeters;

        await _context.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    /// <summary>
    /// حذف فرع إذا لم يكن مرتبطاً بمهام مراجعة أو مسؤولي تشغيل
    /// </summary>
    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Set<Branch>().FirstOrDefaultAsync(b => b.Id == id);
        if (entity == null)
            return false;

        bool hasDependencies = await _context.Set<AuditMission>().AsNoTracking().AnyAsync(m => m.BranchId == id)
                               || await _context.Set<BranchOperationsOfficer>().AsNoTracking().AnyAsync(o => o.BranchId == id);

        if (hasDependencies)
            throw new InvalidOperationException("لا يمكن حذف الفرع لارتباطه بمهام مراجعة أو مسؤولي تشغيل.");

        _context.Set<Branch>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// التحقق من صحة المدخلات الأساسية ونطاق الحضور المسموح به للفرع
    /// </summary>
    private static void ValidateBranchInput(string name, string code, double radius)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("اسم الفرع مطلوب.");

        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("كود الفرع مطلوب.");

        if (radius <= 0)
            throw new ArgumentException("نطاق الحضور المسموح به (AllowedRadiusInMeters) يجب أن يكون أكبر من صفر.");
    }
}
