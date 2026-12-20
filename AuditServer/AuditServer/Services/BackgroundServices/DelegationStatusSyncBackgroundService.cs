#region using
    using AuditServer.Helpers;
    using AuditServer.Services.DelegationService;
#endregion

namespace AuditServer.Services.BackgroundServices;

/// <summary>
/// خدمة خلفية تعمل يومياً عند الساعة 12 منتصف الليل بتوقيت مصر لمزامنة حالات الانتدابات تلقائياً
/// </summary>
public class DelegationStatusSyncBackgroundService(
    IServiceScopeFactory _scopeFactory,
    ILogger<DelegationStatusSyncBackgroundService> _logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("تم بدء خدمة مزامنة حالات الانتدابات بتوقيت مصر.");

        // 1. مزامنة مبدئية عند بدء تشغيل السيرفر لضمان دقة الحالات فوراً
        await RunSyncSafeAsync(stoppingToken);

        // 2. حلقة يومية تعمل عند الساعة 12:00:05 صباحاً بتوقيت مصر
        while (!stoppingToken.IsCancellationRequested)
        {
            var delay = EgyptTimeHelper.GetDelayUntilNextMidnight();
            _logger.LogInformation(
                "المزامنة القادمة لحالات الانتدابات مجدولة بعد {Hours} ساعة و {Minutes} دقيقة (منتصف الليل بتوقيت مصر).",
                (int)delay.TotalHours,
                delay.Minutes);

            try
            {
                await Task.Delay(delay, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }

            await RunSyncSafeAsync(stoppingToken);
        }
    }

    private async Task RunSyncSafeAsync(CancellationToken stoppingToken)
    {
        if (stoppingToken.IsCancellationRequested)
            return;

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var delegationService = scope.ServiceProvider.GetRequiredService<IDelegationRepo>();

            var egyptToday = EgyptTimeHelper.Today;
            int updatedCount = await delegationService.SyncStatusesAsync(egyptToday);

            _logger.LogInformation(
                "تمت مزامنة حالات الانتدابات لتاريخ {EgyptDate:yyyy-MM-dd} (توقيت مصر). عدد السجلات المحدثة: {Count}",
                egyptToday,
                updatedCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "حدث خطأ أثناء المزامنة التلقائية لحالات الانتدابات.");
        }
    }
}
