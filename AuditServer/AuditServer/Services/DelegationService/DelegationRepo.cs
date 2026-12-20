#region using
    using AuditServer.DataBase.DBContext;
    using AuditServer.DataBase.Dtos.DelegationDtos;
    using AuditServer.DataBase.Entities;
    using AuditServer.DataBase.Enums;
    using AuditServer.Helpers;
    using AutoMapper;
    using AutoMapper.QueryableExtensions;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
#endregion

namespace AuditServer.Services.DelegationService;

public class DelegationRepo(
    AppDbContext _context,
    UserManager<ApplicationUser> _userManager,
    IMapper _mapper) : IDelegationRepo
{
    private static readonly string[] PrivilegedRoles =
    [
        "Admin",
        "AuditManager",
        "SubDepartmentManager"
    ];

    public async Task<IEnumerable<DelegationDto>> GetAllAsync(
        string currentUserId,
        int? targetRegionId = null,
        string? delegateeId = null,
        DelegationStatus? status = null)
    {
        if (string.IsNullOrWhiteSpace(currentUserId))
            throw new UnauthorizedAccessException("تعذر التحقق من هوية المستخدم.");

        bool isPrivileged = await IsPrivilegedUserAsync(currentUserId);
        var egyptToday = EgyptTimeHelper.Today;

        var query = _context.Set<AuditorDelegation>().AsNoTracking().AsQueryable();

        if (!isPrivileged)
        {
            query = query.Where(d => d.DelegateeId == currentUserId || d.DelegatorId == currentUserId);
        }
        else if (!string.IsNullOrWhiteSpace(delegateeId))
        {
            query = query.Where(d => d.DelegateeId == delegateeId.Trim());
        }

        if (targetRegionId.HasValue && targetRegionId.Value > 0)
            query = query.Where(d => d.TargetRegionId == targetRegionId.Value);

        if (status.HasValue)
        {
            query = status.Value switch
            {
                DelegationStatus.Pending => query.Where(d => egyptToday < d.StartDate),
                DelegationStatus.Active => query.Where(d => egyptToday >= d.StartDate && egyptToday <= d.EndDate),
                DelegationStatus.Expired => query.Where(d => egyptToday > d.EndDate),
                _ => query
            };
        }

        var items = await query
            .OrderByDescending(d => d.StartDate)
            .ProjectTo<DelegationDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        foreach (var item in items)
        {
            item.Status = ComputeStatus(item.StartDate, item.EndDate, egyptToday);
        }

        return items;
    }

    public async Task<DelegationDto?> GetByIdAsync(int id, string currentUserId)
    {
        if (id <= 0 || string.IsNullOrWhiteSpace(currentUserId))
            return null;

        bool isPrivileged = await IsPrivilegedUserAsync(currentUserId);

        var query = _context.Set<AuditorDelegation>()
            .AsNoTracking()
            .Where(d => d.Id == id);

        if (!isPrivileged)
            query = query.Where(d => d.DelegateeId == currentUserId || d.DelegatorId == currentUserId);

        var dto = await query
            .ProjectTo<DelegationDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        if (dto != null)
            dto.Status = ComputeStatus(dto.StartDate, dto.EndDate, EgyptTimeHelper.Today);

        return dto;
    }

    public async Task<DelegationDto> CreateAsync(string delegatorId, SaveDelegationDto dto)
    {
        if (string.IsNullOrWhiteSpace(delegatorId))
            throw new UnauthorizedAccessException("تعذر التحقق من هوية المسؤول.");

        if (string.IsNullOrWhiteSpace(dto.DelegateeId))
            throw new ArgumentException("المراجع المنتدَب مطلوب.");

        var (startDate, endDate, cleanReason) = ValidateInput(dto.TargetRegionId, dto.StartDate, dto.EndDate, dto.Reason);

        bool delegateeExists = await _userManager.Users
            .AsNoTracking()
            .AnyAsync(u => u.Id == dto.DelegateeId);

        if (!delegateeExists)
            throw new KeyNotFoundException("المراجع المنتدَب غير موجود.");

        bool regionExists = await _context.Set<Region>()
            .AsNoTracking()
            .AnyAsync(r => r.Id == dto.TargetRegionId);

        if (!regionExists)
            throw new KeyNotFoundException("الإقليم المستهدف غير موجود.");

        await EnsureNoOverlappingDelegationAsync(dto.DelegateeId, startDate, endDate);

        var egyptToday = EgyptTimeHelper.Today;
        var entity = _mapper.Map<AuditorDelegation>(dto);
        entity.DelegatorId = delegatorId;
        entity.StartDate = startDate;
        entity.EndDate = endDate;
        entity.Reason = cleanReason;
        entity.Status = ComputeStatus(startDate, endDate, egyptToday);

        _context.Set<AuditorDelegation>().Add(entity);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(entity.Id, delegatorId))!;
    }

    public async Task<DelegationDto?> UpdateAsync(int id, string currentUserId, SaveDelegationDto dto)
    {
        if (id <= 0)
            return null;

        if (string.IsNullOrWhiteSpace(currentUserId))
            throw new UnauthorizedAccessException("تعذر التحقق من هوية المستخدم.");

        var (startDate, endDate, cleanReason) = ValidateInput(dto.TargetRegionId, dto.StartDate, dto.EndDate, dto.Reason);

        var entity = await _context.Set<AuditorDelegation>()
            .FirstOrDefaultAsync(d => d.Id == id);

        if (entity == null)
            return null;

        bool isPrivileged = await IsPrivilegedUserAsync(currentUserId);
        if (!isPrivileged && entity.DelegatorId != currentUserId)
            throw new UnauthorizedAccessException("لا تملك صلاحية تعديل هذا الانتداب.");

        bool regionExists = await _context.Set<Region>()
            .AsNoTracking()
            .AnyAsync(r => r.Id == dto.TargetRegionId);

        if (!regionExists)
            throw new KeyNotFoundException("الإقليم المستهدف غير موجود.");

        await EnsureNoOverlappingDelegationAsync(entity.DelegateeId, startDate, endDate, excludeDelegationId: id);

        entity.TargetRegionId = dto.TargetRegionId;
        entity.StartDate = startDate;
        entity.EndDate = endDate;
        entity.Reason = cleanReason;
        entity.Status = ComputeStatus(startDate, endDate, EgyptTimeHelper.Today);

        await _context.SaveChangesAsync();
        return await GetByIdAsync(id, currentUserId);
    }

    public async Task<bool> DeleteAsync(int id, string currentUserId)
    {
        if (id <= 0)
            return false;

        if (string.IsNullOrWhiteSpace(currentUserId))
            throw new UnauthorizedAccessException("تعذر التحقق من هوية المستخدم.");

        var entity = await _context.Set<AuditorDelegation>()
            .FirstOrDefaultAsync(d => d.Id == id);

        if (entity == null)
            return false;

        bool isPrivileged = await IsPrivilegedUserAsync(currentUserId);
        if (!isPrivileged && entity.DelegatorId != currentUserId)
            throw new UnauthorizedAccessException("لا تملك صلاحية حذف هذا الانتداب.");

        var currentStatus = ComputeStatus(entity.StartDate, entity.EndDate, EgyptTimeHelper.Today);
        if (currentStatus == DelegationStatus.Active && !isPrivileged)
            throw new InvalidOperationException("لا يمكن حذف انتداب نشط حالياً إلا بواسطة المسؤولين.");

        _context.Set<AuditorDelegation>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> SyncStatusesAsync(DateTime? asOfDateEgypt = null)
    {
        var today = (asOfDateEgypt ?? EgyptTimeHelper.Today).Date;

        int updatedPending = await _context.Set<AuditorDelegation>()
            .Where(d => today < d.StartDate && d.Status != DelegationStatus.Pending)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.Status, DelegationStatus.Pending));

        int updatedActive = await _context.Set<AuditorDelegation>()
            .Where(d => today >= d.StartDate && today <= d.EndDate && d.Status != DelegationStatus.Active)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.Status, DelegationStatus.Active));

        int updatedExpired = await _context.Set<AuditorDelegation>()
            .Where(d => today > d.EndDate && d.Status != DelegationStatus.Expired)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.Status, DelegationStatus.Expired));

        return updatedPending + updatedActive + updatedExpired;
    }

    private static DelegationStatus ComputeStatus(DateTime startDate, DateTime endDate, DateTime currentDateEgypt)
    {
        var start = startDate.Date;
        var end = endDate.Date;
        var today = currentDateEgypt.Date;

        if (today < start)
            return DelegationStatus.Pending;

        if (today > end)
            return DelegationStatus.Expired;

        return DelegationStatus.Active;
    }

    private static (DateTime StartDate, DateTime EndDate, string CleanReason) ValidateInput(
        int targetRegionId,
        DateTime startDate,
        DateTime endDate,
        string reason)
    {
        if (targetRegionId <= 0)
            throw new ArgumentException("الإقليم المستهدف غير صالح.");

        var normalizedStart = DateTime.SpecifyKind(startDate.Date, DateTimeKind.Unspecified);
        var normalizedEnd = DateTime.SpecifyKind(endDate.Date, DateTimeKind.Unspecified);

        if (normalizedEnd < normalizedStart)
            throw new ArgumentException("تاريخ نهاية الانتداب يجب أن يكون مساوياً لتاريخ البداية أو بعده.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("سبب الانتداب مطلوب.");

        string cleanReason = reason.Trim();
        if (cleanReason.Length > 500)
            throw new ArgumentException("سبب الانتداب يجب ألا يتجاوز 500 حرف.");

        return (normalizedStart, normalizedEnd, cleanReason);
    }

    private async Task EnsureNoOverlappingDelegationAsync(
        string delegateeId,
        DateTime startDate,
        DateTime endDate,
        int? excludeDelegationId = null)
    {
        bool overlaps = await _context.Set<AuditorDelegation>()
            .AsNoTracking()
            .AnyAsync(d => d.DelegateeId == delegateeId &&
                           (!excludeDelegationId.HasValue || d.Id != excludeDelegationId.Value) &&
                           d.StartDate <= endDate &&
                           d.EndDate >= startDate);

        if (overlaps)
            throw new InvalidOperationException("يوجد انتداب آخر لنفس المراجع متداخل مع هذه الفترة الزمنية.");
    }

    private async Task<bool> IsPrivilegedUserAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            throw new UnauthorizedAccessException("المستخدم غير موجود.");

        var roles = await _userManager.GetRolesAsync(user);
        return roles.Any(r => PrivilegedRoles.Contains(r, StringComparer.OrdinalIgnoreCase));
    }
}