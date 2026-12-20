using AuditServer.DataBase.DBContext;
using AuditServer.DataBase.Dtos.AttendanceDtos;
using AuditServer.DataBase.Entities;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuditServer.Services.AttendanceServices;
/// <summary>
/// تنفيذ خدمة الحضور والإذن مع التحقق الجغرافي الدقيق (Haversine) وحماية نطاق البيانات
/// </summary>
public class AttendanceRepo(
    AppDbContext _context,
    UserManager<ApplicationUser> _userManager,
    IMapper _mapper) : IAttendanceRepo
{
    private const double MaxAllowedMeters = 500.0;

    private static readonly string[] PrivilegedRoles =
    [
        "Admin",
        "AuditManager",
        "SubDepartmentManager",
        "RegionalManager"
    ];

    /// <summary>
    /// تسجيل حضور أو إذن ويرفض العملية فوراً إذا كان المراجع خارج النطاق المسموح للفرع
    /// </summary>
    public async Task<DailyAttendanceDto> RecordAsync(string currentUserId, RecordAttendanceDto dto)
    {
        if (string.IsNullOrWhiteSpace(currentUserId))
            throw new UnauthorizedAccessException("تعذر التحقق من هوية المستخدم.");

        if (dto.BranchId <= 0)
            throw new ArgumentException("معرف الفرع غير صالح.");

        if (!Enum.IsDefined(dto.Type))
            throw new ArgumentException("نوع التسجيل (حضور أو إذن) غير صالح.");

        ValidateCoordinates(dto.Latitude, dto.Longitude);

        var branch = await _context.Set<Branch>()
            .AsNoTracking()
            .Select(b => new
            {
                b.Id,
                b.Latitude,
                b.Longitude,
                b.AllowedRadiusInMeters
            })
            .FirstOrDefaultAsync(b => b.Id == dto.BranchId)
            ?? throw new KeyNotFoundException("الفرع المحدد غير موجود.");

        // الحد الأقصى المسموح 200 متر ولا يتجاوز AllowedRadiusInMeters للفرع إن كان أقل وموجباً
        double effectiveMaxRadius = branch.AllowedRadiusInMeters > 0
            ? Math.Min(branch.AllowedRadiusInMeters, MaxAllowedMeters)
            : MaxAllowedMeters;

        double distance = CalculateDistanceInMeters(
            (double)dto.Latitude,
            (double)dto.Longitude,
            (double)branch.Latitude,
            (double)branch.Longitude);

        if (distance > effectiveMaxRadius)
        {
            throw new InvalidOperationException(
                $"أنت خارج النطاق الجغرافي المسموح للفرع (الحد الأقصى المسموح: {effectiveMaxRadius} م).");
        }

        var nowUtc = DateTime.UtcNow;
        var todayUtc = nowUtc.Date;

        bool alreadyRecorded = await _context.Set<DailyAttendance>()
            .AsNoTracking()
            .AnyAsync(da => da.AuditorId == currentUserId &&
                            da.AttendanceDate == todayUtc &&
                            da.Type == dto.Type);

        if (alreadyRecorded)
            throw new InvalidOperationException("تم تسجيل هذا النوع من الحضور/الإذن مسبقاً لهذا اليوم.");

        var record = new DailyAttendance
        {
            AuditorId = currentUserId,
            BranchId = dto.BranchId,
            Type = dto.Type,
            AttendanceDate = todayUtc,
            RecordedAt = nowUtc,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude
        };

        _context.Set<DailyAttendance>().Add(record);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // حماية إضافية ضد الطلبات المتزامنة (Race Condition) مع الفهرس الفريد
            throw new InvalidOperationException("تم تسجيل هذا النوع من الحضور/الإذن مسبقاً لهذا اليوم.");
        }

        return await _context.Set<DailyAttendance>()
            .AsNoTracking()
            .Where(da => da.Id == record.Id)
            .ProjectTo<DailyAttendanceDto>(_mapper.ConfigurationProvider)
            .FirstAsync();
    }

    /// <summary>
    /// جلب سجلات الحضور مع تقييد المستخدم غير الإداري بسجلاته فقط
    /// </summary>
    public async Task<IEnumerable<DailyAttendanceDto>> GetAllAsync(
        string currentUserId,
        DateTime? date = null,
        int? year = null,
        int? month = null,
        int? branchId = null,
        string? auditorId = null)
    {
        if (string.IsNullOrWhiteSpace(currentUserId))
            throw new UnauthorizedAccessException("تعذر التحقق من هوية المستخدم.");

        var currentUser = await _userManager.FindByIdAsync(currentUserId);
        if (currentUser == null)
            throw new UnauthorizedAccessException("المستخدم غير موجود.");

        var roles = await _userManager.GetRolesAsync(currentUser);
        bool canViewAll = roles.Any(r => PrivilegedRoles.Contains(r, StringComparer.OrdinalIgnoreCase));

        var query = _context.Set<DailyAttendance>().AsNoTracking().AsQueryable();

        if (!canViewAll)
        {
            query = query.Where(da => da.AuditorId == currentUserId);
        }
        else if (!string.IsNullOrWhiteSpace(auditorId))
        {
            query = query.Where(da => da.AuditorId == auditorId.Trim());
        }

        // فلترة بيوم محدد أو بشهر كامل (مع إمكانية تحديد السنة)
        if (date.HasValue)
        {
            var targetDate = date.Value.Date;
            query = query.Where(da => da.AttendanceDate == targetDate);
        }
        else if (month.HasValue || year.HasValue)
        {
            if (month.HasValue && month.Value is < 1 or > 12)
                throw new ArgumentException("قيمة الشهر يجب أن تكون بين 1 و 12.");

            if (year.HasValue && year.Value is < 2000 or > 2100)
                throw new ArgumentException("قيمة السنة غير صالحة.");

            int targetYear = year ?? DateTime.UtcNow.Year;

            if (month.HasValue)
            {
                var startOfMonth = new DateTime(targetYear, month.Value, 1, 0, 0, 0, DateTimeKind.Utc);
                var startOfNextMonth = startOfMonth.AddMonths(1);

                // استخدام مدى زمني [Start, End) يخلي SQL يستخدم Index بكفاءة عالية
                query = query.Where(da => da.AttendanceDate >= startOfMonth && da.AttendanceDate < startOfNextMonth);
            }
            else
            {
                var startOfYear = new DateTime(targetYear, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                var startOfNextYear = startOfYear.AddYears(1);

                query = query.Where(da => da.AttendanceDate >= startOfYear && da.AttendanceDate < startOfNextYear);
            }
        }

        if (branchId.HasValue && branchId.Value > 0)
            query = query.Where(da => da.BranchId == branchId.Value);

        return await query
            .OrderByDescending(da => da.RecordedAt)
            .ProjectTo<DailyAttendanceDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    /// <summary>
    /// التحقق من صحة إحداثيات خطوط العرض والطول
    /// </summary>
    private static void ValidateCoordinates(decimal latitude, decimal longitude)
    {
        if (latitude is < -90m or > 90m)
            throw new ArgumentException("قيمة خط العرض (Latitude) يجب أن تكون بين -90 و 90.");

        if (longitude is < -180m or > 180m)
            throw new ArgumentException("قيمة خط الطول (Longitude) يجب أن تكون بين -180 و 180.");
    }

    /// <summary>
    /// حساب المسافة بالمتر بين نقطتين جغرافيتين باستخدام معادلة Haversine
    /// </summary>
    private static double CalculateDistanceInMeters(double lat1, double lon1, double lat2, double lon2)
    {
        const double earthRadiusMeters = 6371000.0;

        static double ToRadians(double deg) => deg * (Math.PI / 180.0);

        double dLat = ToRadians(lat2 - lat1);
        double dLon = ToRadians(lon2 - lon1);

        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return earthRadiusMeters * c;
    }
}
