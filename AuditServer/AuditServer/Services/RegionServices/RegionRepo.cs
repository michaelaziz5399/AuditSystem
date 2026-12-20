using AuditServer.DataBase.DBContext;
using AuditServer.DataBase.Dtos.RegionDtos;
using AuditServer.DataBase.Entities;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace AuditServer.Services.RegionServices;

/// <summary>
/// تنفيذ خدمة الأقاليم الجغرافية مع التحقق من عدم وجود محافظات أو تكليفات مرتبطة قبل الحذف
/// </summary>
public class RegionRepo(AppDbContext _context, IMapper _mapper) : IRegionRepo
{
    /// <summary>
    /// جلب قائمة الأقاليم مع دعم البحث بالاسم أو الكود
    /// </summary>
    public async Task<IEnumerable<RegionDto>> GetAllAsync(string? searchTerm = null)
    {
        var query = _context.Set<Region>().AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            string term = searchTerm.Trim();
            query = query.Where(r => r.Name.Contains(term) || r.Code.Contains(term));
        }

        return await query
            .OrderBy(r => r.Name)
            .ProjectTo<RegionDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    /// <summary>
    /// جلب بيانات إقليم محدد حسب المعرف
    /// </summary>
    public async Task<RegionDto?> GetByIdAsync(int id)
    {
        return await _context.Set<Region>()
            .AsNoTracking()
            .Where(r => r.Id == id)
            .ProjectTo<RegionDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// إنشاء إقليم جديد بعد التحقق من صحة الاسم وعدم تكرار الكود
    /// </summary>
    public async Task<RegionDto> CreateAsync(CreateRegionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("اسم الإقليم مطلوب.");

        string cleanCode = dto.Code.Trim();
        if (!string.IsNullOrEmpty(cleanCode))
        {
            bool codeExists = await _context.Set<Region>()
                .AsNoTracking()
                .AnyAsync(r => r.Code == cleanCode);

            if (codeExists)
                throw new InvalidOperationException("كود الإقليم مستخدم بالفعل.");
        }

        var entity = _mapper.Map<Region>(dto);
        entity.Name = dto.Name.Trim();
        entity.Code = cleanCode;

        _context.Set<Region>().Add(entity);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(entity.Id))!;
    }

    /// <summary>
    /// تحديث بيانات إقليم قائم
    /// </summary>
    public async Task<RegionDto?> UpdateAsync(int id, UpdateRegionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("اسم الإقليم مطلوب.");

        var entity = await _context.Set<Region>().FirstOrDefaultAsync(r => r.Id == id);
        if (entity == null)
            return null;

        string cleanCode = dto.Code.Trim();
        if (!string.IsNullOrEmpty(cleanCode))
        {
            bool codeExists = await _context.Set<Region>()
                .AsNoTracking()
                .AnyAsync(r => r.Id != id && r.Code == cleanCode);

            if (codeExists)
                throw new InvalidOperationException("كود الإقليم مستخدم بالفعل لإقليم آخر.");
        }

        entity.Name = dto.Name.Trim();
        entity.Code = cleanCode;

        await _context.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    /// <summary>
    /// حذف إقليم إذا لم يكن مرتبطاً بمحافظات أو تكليفات إقليمية
    /// </summary>
    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Set<Region>().FirstOrDefaultAsync(r => r.Id == id);
        if (entity == null)
            return false;

        bool hasDependencies = await _context.Set<Governorate>().AsNoTracking().AnyAsync(g => g.RegionId == id)
                               || await _context.Set<RegionalDirective>().AsNoTracking().AnyAsync(rd => rd.RegionId == id);

        if (hasDependencies)
            throw new InvalidOperationException("لا يمكن حذف الإقليم لارتباطه بمحافظات أو تكليفات إقليمية.");

        _context.Set<Region>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
