using AuditServer.DataBase.DBContext;
using AuditServer.DataBase.Dtos.AuditorDtos;
using AuditServer.DataBase.Entities;
using AuditServer.DataBase.Enums;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuditServer.Services.AuditorService
{
    public class AuditorRepo(AppDbContext _context, IMapper _mapper , UserManager<ApplicationUser> _userManager ) : IAuditorRepo
    {

        /// <summary>
        /// جلب المراجعين وفق الصلاحيات والفلاتر المحددة في استعلامات مبسطة وسريعة
        /// </summary>
        public async Task<IEnumerable<AuditorResponseDto>> GetAllAuditorsAsync(
            string currentUserId,
            AuditorFilterDto? filter = null)
        {
            filter ??= new AuditorFilterDto();
            int pageNumber = filter.PageNumber < 1 ? 1 : filter.PageNumber;
            int pageSize = filter.PageSize < 1 ? 20 : Math.Min(filter.PageSize, 100);

            var query = _context.Users.AsNoTracking().AsQueryable();

            // 1. حراسة المدير الإقليمي: يرى فقط المراجعين في مناطقه (أو المنتدبين عليها إذا فُعّل)
            var currentUser = await _userManager.FindByIdAsync(currentUserId);
            bool isRegionalManager = currentUser != null &&
                                     await _userManager.IsInRoleAsync(currentUser, "RegionalManager");

            List<int>? managerRegionIds = null;
            if (isRegionalManager)
            {
                managerRegionIds = await _context.Set<UserRegion>()
                    .AsNoTracking()
                    .Where(ur => ur.UserId == currentUserId)
                    .Select(ur => ur.RegionId)
                    .Distinct()
                    .ToListAsync();

                var activeDelegatedToManagerRegions = GetActiveDelegatedUserIdsQuery(managerRegionIds, DateTime.UtcNow);

                query = query.Where(u =>
                    u.Id != currentUserId &&
                    (u.UserRegions.Any(ur => managerRegionIds.Contains(ur.RegionId)) ||
                     (filter.IncludeDelegated && activeDelegatedToManagerRegions.Contains(u.Id))));
            }

            // 2. تصفية حسب الدور المطلوب (إن وُجد)
            if (!string.IsNullOrWhiteSpace(filter.RoleName))
            {
                string targetRole = filter.RoleName.Trim();
                var userIdsInRole = (
                    from ur in _context.UserRoles.AsNoTracking()
                    join r in _context.Roles.AsNoTracking() on ur.RoleId equals r.Id
                    where r.Name == targetRole
                    select ur.UserId
                ).Distinct();

                query = query.Where(u => userIdsInRole.Contains(u.Id));
            }

            // 3. تصفية حسب مهمة محددة (مناسب لرؤساء الفرق)
            if (filter.MissionId.HasValue)
            {
                int missionId = filter.MissionId.Value;
                query = query.Where(u => u.MissionAuditors.Any(ma => ma.MissionId == missionId));
            }

            // 4. تصفية حسب إقليم معين (الأساسيين في الإقليم + المنتدبين عليه حسب IncludeDelegated)
            List<int>? targetRegionIds = null;
            if (filter.RegionId.HasValue)
            {
                int regionId = filter.RegionId.Value;
                targetRegionIds = new List<int> { regionId };

                var activeDelegatedToRegion = GetActiveDelegatedUserIdsQuery(targetRegionIds, DateTime.UtcNow);

                query = query.Where(u =>
                    u.UserRegions.Any(ur => ur.RegionId == regionId) ||
                    (filter.IncludeDelegated && activeDelegatedToRegion.Contains(u.Id)));
            }

            // 5. تصفية حالة النشاط والبحث النصي
            if (filter.IsActive.HasValue)
            {
                query = query.Where(u => u.IsActive == filter.IsActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                string term = filter.SearchTerm.Trim();
                query = query.Where(u =>
                    u.FullName.Contains(term) ||
                    u.EmployeeCode.Contains(term) ||
                    (u.Email != null && u.Email.Contains(term)));
            }

            // 6. الإسقاط إلى DTO والترقيم في استعلام واحد
            var auditors = await query
                .OrderBy(u => u.FullName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<AuditorResponseDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            if (auditors.Count == 0)
                return auditors;

            var auditorIds = auditors.Select(a => a.Id).ToList();

            // 7. جلب الأدوار في استعلام مجمّع واحد
            var userRolesLookup = await (
                from ur in _context.UserRoles.AsNoTracking()
                join r in _context.Roles.AsNoTracking() on ur.RoleId equals r.Id
                where auditorIds.Contains(ur.UserId)
                select new { ur.UserId, RoleName = r.Name }
            ).ToListAsync();

            var rolesByUserId = userRolesLookup
                .GroupBy(x => x.UserId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.RoleName).FirstOrDefault(name => !string.IsNullOrEmpty(name)) ?? string.Empty
                );

            // 8. تحديد حالة الانتداب النشط ومصدر الانتداب ضمن نطاق الإقليم المطلوب (إن وُجد)
            var effectiveRegionIds = targetRegionIds ?? managerRegionIds;
            var now = DateTime.UtcNow;

            var delegationsQuery = _context.Set<AuditorDelegation>()
                .AsNoTracking()
                .Where(d => auditorIds.Contains(d.DelegateeId) &&
                            d.Status == DelegationStatus.Active &&
                            d.StartDate <= now &&
                            d.EndDate >= now);

            if (effectiveRegionIds != null && effectiveRegionIds.Count > 0)
            {
                delegationsQuery = delegationsQuery.Where(d =>
                    d.Delegator.UserRegions.Any(ur => effectiveRegionIds.Contains(ur.RegionId)) ||
                    d.Delegatee.MissionAuditors.Any(ma => effectiveRegionIds.Contains(ma.Mission.Branch.Governorate.RegionId)));
            }

            var activeDelegations = await delegationsQuery
                .Select(d => new
                {
                    d.DelegateeId,
                    DelegatorName = d.Delegator.FullName
                })
                .ToListAsync();

            var delegationByDelegateeId = activeDelegations
                .GroupBy(x => x.DelegateeId)
                .ToDictionary(g => g.Key, g => g.First().DelegatorName);

            foreach (var auditor in auditors)
            {
                auditor.Role = rolesByUserId.GetValueOrDefault(auditor.Id, string.Empty);

                if (delegationByDelegateeId.TryGetValue(auditor.Id, out var delegatorName))
                {
                    auditor.IsDelegated = true;
                    auditor.DelegatedFrom = delegatorName;
                }
            }

            return auditors;
        }

        public async Task<AuditorDetailsResponseDto?> GetAuditorByIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return null;

            // 1. جلب بيانات المراجع بالتفصيل عبر ProjectTo مع AsNoTracking
            var auditor = await _context.Users
                .AsNoTracking()
                .Where(u => u.Id == id)
                .ProjectTo<AuditorDetailsResponseDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (auditor == null)
                return null;

            // 2. جلب اسم الـ Role مباشرة عبر Join على UserRoles و Roles
            auditor.Role = await (
                from ur in _context.UserRoles.AsNoTracking()
                join r in _context.Roles.AsNoTracking() on ur.RoleId equals r.Id
                where ur.UserId == auditor.Id && r.Name != null && r.Name != ""
                select r.Name
            ).FirstOrDefaultAsync() ?? string.Empty;

            return auditor;
        }

        public async Task<bool> ToggleActiveStatusAsync(string id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAuditorAsync(string id, UpdateAuditorDto dto)
        {
            //  التحقق الأمني: مطابقة الـ ID القادم من الـ Route مع الـ DTO
            if (id != dto.Id)
            {
                return false;
            }

            // جلب المراجع مع المناطق المرتبطة به من الداتابيز
            var user = await _context.Users
                .Include(u => u.UserRegions)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null) return false;

            //  استخدام الـ AutoMapper لتحديث بيانات المراجع الأساسية دفعة واحدة
            _mapper.Map(dto, user);

            // تحديث الـ UserName في حال تغير الـ Email (تأمين إضافي لـ ASP.NET Identity)
            user.UserName = dto.Email;

            //  مزامنة المناطق بذكاء (Smart Sync) - لا يتم التعديل إلا عند حدوث تغيير حقيقي
            var existingRegionIds = user.UserRegions.Select(ur => ur.RegionId).OrderBy(regId => regId).ToList();
            var newRegionIds = dto.RegionIds.OrderBy(regId => regId).ToList();

            bool areRegionsChanged = !existingRegionIds.SequenceEqual(newRegionIds);

            if (areRegionsChanged)
            {
                user.UserRegions.Clear();
                foreach (var regionId in newRegionIds)
                {
                    user.UserRegions.Add(new UserRegion { UserId = user.Id, RegionId = regionId });
                }
            }

            // حفظ التغييرات دفعة واحدة في قاعدة البيانات
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(bool Success, string Message)> DeleteAuditorSafelyAsync(string id)
        {
            // 1. التأكد أولاً هل المستخدم موجود في الداتابيز أساساً أم لا (سرعة فائقة)
            var userExists = await _context.Users.AnyAsync(u => u.Id == id);
            if (!userExists)
                return (false, "المراجع غير موجود.");

            // 2. الفحص الشامل والسريع عبر قاعدة البيانات مباشرة (Database-Level AnyAsync Checks)
            // بنتاكد إنه ملوش أي بصمة في كل الجداول المرتبطة بحسابه
            bool hasRelations =
                await _context.Set<MissionAuditor>().AnyAsync(ma => ma.AuditorId == id) ||
                await _context.Set<MissionOfficerAssignment>().AnyAsync(moa => moa.AssignedAuditorId == id) ||
                await _context.Set<MissionClientSample>().AnyAsync(mcs => mcs.AssignedAuditorId == id) ||
                await _context.Set<AuditFinding>().AnyAsync(af => af.CreatedByAuditorId == id) ||
                await _context.Set<DailyAttendance>().AnyAsync(da => da.AuditorId == id) ||
                await _context.Set<AuditorDelegation>().AnyAsync(ad => ad.DelegatorId == id || ad.DelegateeId == id) ||
                await _context.Set<RefreshToken>().AnyAsync(rt => rt.UserId == id); // تم إضافة جدول الـ RefreshTokens للأمان الكامل

            // 3. لو وجدنا أي ارتباط في أي جدول من السبعة، نرفض الحذف فوراً وننصحه بالإلغاء الآمن
            if (hasRelations)
            {
                return (false, "لا يمكن حذف هذا المراجع لأنه مرتبط بسجلات ومهام سابقة في النظام. يمكنك إلغاء تفعيل حسابه (Toggle Active) بدلاً من الحذف الحقيقي.");
            }

            // 4. لو الكشف سليم 100% وملوش طوبة واحدة مبنية باسمه، نجيبه ونحذفه بثلاثة أمان تامة
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }

            return (true, "تم حذف المراجع بنجاح لعدم وجود أي ارتباطات سابقة باسمه.");
        }

        /// <summary>
        /// استعلام فرعي لإرجاع معرفات المراجعين المنتدبين حالياً والمرتبطين بالأقاليم المحددة
        /// </summary>
        private IQueryable<string> GetActiveDelegatedUserIdsQuery(List<int> regionIds, DateTime utcNow)
        {
            return _context.Set<AuditorDelegation>()
                .AsNoTracking()
                .Where(d => d.Status == DelegationStatus.Active &&
                            d.StartDate <= utcNow &&
                            d.EndDate >= utcNow &&
                            (d.Delegator.UserRegions.Any(ur => regionIds.Contains(ur.RegionId)) ||
                             d.Delegatee.MissionAuditors.Any(ma => regionIds.Contains(ma.Mission.Branch.Governorate.RegionId))))
                .Select(d => d.DelegateeId)
                .Distinct();
        }
    }
}
