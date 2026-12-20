using AuditServer.DataBase.DBContext;
using AuditServer.DataBase.Dtos.GovernorateDtos;
using AuditServer.DataBase.Entities;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace AuditServer.Services.GovernorateServices;

/// <summary>
/// تنفيذ خدمة المحافظات مع التحقق من ارتباطها بالإقليم ومنع الحذف بوجود فروع
/// </summary>
public class GovernorateRepo(AppDbContext _context, IMapper _mapper) : IGovernorateRepo
{
    /// <summary>
    /// جلب المحافظات مع إمكانية التصفية حسب الإقليم أو البحث بالاسم
    /// </summary>
    public async Task<IEnumerable<GovernorateDto>> GetAllAsync(int? regionId = null, string? searchTerm = null)
    {
        var query = _context.Set<Governorate>().AsNoTracking().AsQueryable();

        if (regionId.HasValue)
            query = query.Where(g => g.RegionId == regionId.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            string term = searchTerm.Trim();
            query = query.Where(g => g.Name.Contains(term));
        }

        return await query
            .OrderBy(g => g.Name)
            .ProjectTo<GovernorateDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    /// <summary>
    /// جلب بيانات محافظة محددة حسب المعرف
    /// </summary>
    public async Task<GovernorateDto?> GetByIdAsync(int id)
    {
        return await _context.Set<Governorate>()
            .AsNoTracking()
            .Where(g => g.Id == id)
            .ProjectTo<GovernorateDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// إنشاء محافظة جديدة بعد التحقق من وجود الإقليم التابع له
    /// </summary>
    public async Task<GovernorateDto> CreateAsync(CreateGovernorateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("اسم المحافظة مطلوب.");

        bool regionExists = await _context.Set<Region>()
            .AsNoTracking()
            .AnyAsync(r => r.Id == dto.RegionId);

        if (!regionExists)
            throw new KeyNotFoundException("الإقليم المحدد غير موجود.");

        var entity = _mapper.Map<Governorate>(dto);
        entity.Name = dto.Name.Trim();

        _context.Set<Governorate>().Add(entity);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(entity.Id))!;
    }

    /// <summary>
    /// تحديث بيانات محافظة قائمة والتحقق من سلامة الإقليم
    /// </summary>
    public async Task<GovernorateDto?> UpdateAsync(int id, UpdateGovernorateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("اسم المحافظة مطلوب.");

        var entity = await _context.Set<Governorate>().FirstOrDefaultAsync(g => g.Id == id);
        if (entity == null)
            return null;

        bool regionExists = await _context.Set<Region>()
            .AsNoTracking()
            .AnyAsync(r => r.Id == dto.RegionId);

        if (!regionExists)
            throw new KeyNotFoundException("الإقليم المحدد غير موجود.");

        entity.Name = dto.Name.Trim();
        entity.RegionId = dto.RegionId;

        await _context.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    /// <summary>
    /// حذف محافظة إذا لم يكن لها فروع مرتبطة
    /// </summary>
    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Set<Governorate>().FirstOrDefaultAsync(g => g.Id == id);
        if (entity == null)
            return false;

        bool hasBranches = await _context.Set<Branch>()
            .AsNoTracking()
            .AnyAsync(b => b.GovernorateId == id);

        if (hasBranches)
            throw new InvalidOperationException("لا يمكن حذف المحافظة لوجود فروع مرتبطة بها.");

        _context.Set<Governorate>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
