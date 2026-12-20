using AuditServer.DataBase.DBContext;
using AuditServer.DataBase.Dtos.RegionalDirectiveDto;
using AuditServer.DataBase.Entities;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuditServer.Services.RegionalDirectiveServices
{
    public class RegionalDirectiveRepo(AppDbContext _context , IMapper _mapper , UserManager<ApplicationUser> _userManager) : IRegionalDirectiveRepo
    {

        /// <summary>
        /// جلب التكليفات الإقليمية المختصرة مع تطبيق حراسة المدير الإقليمي
        /// </summary>
        public async Task<IEnumerable<RegionalDirectiveSummaryDto>> GetAllAsync(string currentUserId, int? regionId = null)
        {
            var query = _context.Set<RegionalDirective>()
                .AsNoTracking()
                .AsQueryable();

            // تطبيق فلتر الإقليم إذا طُلب
            if (regionId.HasValue)
            {
                query = query.Where(rd => rd.RegionId == regionId.Value);
            }

            // حراسة المدير الإقليمي: يرى فقط تكليفات مناطقه المسندة إليه
            var allowedRegionIds = await GetAllowedRegionIdsForManagerAsync(currentUserId);
            if (allowedRegionIds != null)
            {
                query = query.Where(rd => allowedRegionIds.Contains(rd.RegionId));
            }

            return await query
                .OrderByDescending(rd => rd.IssuedAt)
                .ProjectTo<RegionalDirectiveSummaryDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        /// <summary>
        /// جلب تفاصيل تكليف إقليمي واحد مع المهام الفرعية المختصرة
        /// </summary>
        public async Task<RegionalDirectiveDetailsDto?> GetByIdAsync(int id, string currentUserId)
        {
            var query = _context.Set<RegionalDirective>()
                .AsNoTracking()
                .Where(rd => rd.Id == id);

            // التحقق من نطاق الإقليم للمدير الإقليمي
            var allowedRegionIds = await GetAllowedRegionIdsForManagerAsync(currentUserId);
            if (allowedRegionIds != null)
            {
                query = query.Where(rd => allowedRegionIds.Contains(rd.RegionId));
            }

            return await query
                .ProjectTo<RegionalDirectiveDetailsDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// إنشاء تكليف إقليمي جديد والتحقق من سلامة التاريخ والكيانات المرتبطة
        /// </summary>
        public async Task<RegionalDirectiveDetailsDto> CreateAsync(CreateRegionalDirectiveDto dto, string currentUserId)
        {
            ValidateDateRange(dto.StartDate, dto.EndDate);

            // التحقق من نطاق الصلاحيات على الإقليم المختار
            var allowedRegionIds = await GetAllowedRegionIdsForManagerAsync(currentUserId);
            if (allowedRegionIds != null && !allowedRegionIds.Contains(dto.RegionId))
            {
                throw new UnauthorizedAccessException("لا تملك صلاحية إنشاء تكليف لهذا الإقليم.");
            }

            // التحقق من وجود الإقليم
            bool regionExists = await _context.Set<Region>()
                .AsNoTracking()
                .AnyAsync(r => r.Id == dto.RegionId);

            if (!regionExists)
            {
                throw new KeyNotFoundException("الإقليم المحدد غير موجود.");
            }

            // تحديد المدير الإقليمي المسؤول عن التكليف
            string managerId = !string.IsNullOrWhiteSpace(dto.RegionalManagerId)
                ? dto.RegionalManagerId
                : await ResolveDefaultManagerIdForRegionAsync(dto.RegionId)
                  ?? throw new InvalidOperationException("لم يتم تحديد مدير إقليمي لهذا التكليف.");

            bool managerExists = await _context.Users
                .AsNoTracking()
                .AnyAsync(u => u.Id == managerId && u.IsActive);

            if (!managerExists)
            {
                throw new KeyNotFoundException("المدير الإقليمي المحدد غير موجود أو غير نشط.");
            }

            var entity = _mapper.Map<RegionalDirective>(dto);
            entity.RegionalManagerId = managerId;
            entity.IssuedAt = DateTime.UtcNow;

            _context.Set<RegionalDirective>().Add(entity);
            await _context.SaveChangesAsync();

            var created = await GetByIdAsync(entity.Id, currentUserId);
            return created!;
        }

        /// <summary>
        /// تحديث تكليف إقليمي والتحقق من عدم تعارض التواريخ مع المهام الفرعية
        /// </summary>
        public async Task<RegionalDirectiveDetailsDto?> UpdateAsync(int id, UpdateRegionalDirectiveDto dto, string currentUserId)
        {
            ValidateDateRange(dto.StartDate, dto.EndDate);

            var entity = await _context.Set<RegionalDirective>()
                .FirstOrDefaultAsync(rd => rd.Id == id);

            if (entity == null)
                return null;

            var allowedRegionIds = await GetAllowedRegionIdsForManagerAsync(currentUserId);
            if (allowedRegionIds != null && !allowedRegionIds.Contains(entity.RegionId))
            {
                throw new UnauthorizedAccessException("لا تملك صلاحية تعديل هذا التكليف.");
            }

            bool managerExists = await _context.Users
                .AsNoTracking()
                .AnyAsync(u => u.Id == dto.RegionalManagerId && u.IsActive);

            if (!managerExists)
            {
                throw new KeyNotFoundException("المدير الإقليمي المحدد غير موجود أو غير نشط.");
            }

            // التحقق من أن النطاق الزمني الجديد يغطي المهام الفرعية المرتبطة بالتكليف
            bool hasOutOfRangeMission = await _context.Set<AuditMission>()
                .AsNoTracking()
                .AnyAsync(m => m.RegionalDirectiveId == id &&
                               (m.StartDate < dto.StartDate || m.EndDate > dto.EndDate));

            if (hasOutOfRangeMission)
            {
                throw new InvalidOperationException("لا يمكن تقليص فترة التكليف لأن هناك مهام فرعية خارج النطاق الزمني الجديد.");
            }

            _mapper.Map(dto, entity);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(id, currentUserId);
        }

        /// <summary>
        /// حذف تكليف إقليمي إذا لم يكن له مهام فرعية مرتبطة
        /// </summary>
        public async Task<bool> DeleteAsync(int id, string currentUserId)
        {
            var entity = await _context.Set<RegionalDirective>()
                .FirstOrDefaultAsync(rd => rd.Id == id);

            if (entity == null)
                return false;

            var allowedRegionIds = await GetAllowedRegionIdsForManagerAsync(currentUserId);
            if (allowedRegionIds != null && !allowedRegionIds.Contains(entity.RegionId))
            {
                throw new UnauthorizedAccessException("لا تملك صلاحية حذف هذا التكليف.");
            }

            bool hasMissions = await _context.Set<AuditMission>()
                .AsNoTracking()
                .AnyAsync(m => m.RegionalDirectiveId == id);

            if (hasMissions)
            {
                throw new InvalidOperationException("لا يمكن حذف التكليف الإقليمي لوجود مهام فرعية مرتبطة به.");
            }

            _context.Set<RegionalDirective>().Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// التحقق من أن تاريخ النهاية لا يسبق تاريخ البداية
        /// </summary>
        private static void ValidateDateRange(DateTime startDate, DateTime endDate)
        {
            if (endDate < startDate)
            {
                throw new ArgumentException("تاريخ النهاية يجب أن يكون أكبر من أو يساوي تاريخ البداية.");
            }
        }

        /// <summary>
        /// إرجاع قائمة أرقام الأقاليم المسموحة للمدير الإقليمي، أو null إذا لم يكن مقيداً بإقليم
        /// </summary>
        private async Task<List<int>?> GetAllowedRegionIdsForManagerAsync(string currentUserId)
        {
            if (string.IsNullOrWhiteSpace(currentUserId))
                return new List<int>();

            var user = await _userManager.FindByIdAsync(currentUserId);
            if (user == null)
                return new List<int>();

            bool isRegionalManager = await _userManager.IsInRoleAsync(user, "RegionalManager");
            if (!isRegionalManager)
                return null; // غير مقيد بإقليم (مثل الإدارة العليا)

            return await _context.Set<UserRegion>()
                .AsNoTracking()
                .Where(ur => ur.UserId == currentUserId)
                .Select(ur => ur.RegionId)
                .Distinct()
                .ToListAsync();
        }

        /// <summary>
        /// محاولة تحديد المدير الإقليمي الافتراضي المسند للإقليم في جدول UserRegions
        /// </summary>
        private async Task<string?> ResolveDefaultManagerIdForRegionAsync(int regionId)
        {
            return await (
                from ur in _context.Set<UserRegion>().AsNoTracking()
                join u in _context.Users.AsNoTracking() on ur.UserId equals u.Id
                join userRole in _context.UserRoles.AsNoTracking() on u.Id equals userRole.UserId
                join role in _context.Roles.AsNoTracking() on userRole.RoleId equals role.Id
                where ur.RegionId == regionId && u.IsActive && role.Name == "RegionalManager"
                select u.Id
            ).FirstOrDefaultAsync();
        }

    }
}
