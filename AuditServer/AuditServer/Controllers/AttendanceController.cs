using AuditServer.DataBase.Dtos.AttendanceDtos;
using AuditServer.Services.AttendanceServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AuditServer.Controllers;

/// <summary>
/// نقاط الوصول الخاصة بتسجيل ومتابعة الحضور والإذن اليومي في الفروع
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AttendanceController(IAttendanceRepo _attendanceService) : ControllerBase
{
    /// <summary>
    /// تسجيل حضور أو إذن للمراجع الحالي في فرع محدد بشرط التواجد داخل النطاق المسموح
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(DailyAttendanceDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Record([FromBody] RecordAttendanceDto dto)
    {
        try
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(currentUserId))
                return Unauthorized(new { IsSuccess = false, Message = "تعذر التحقق من هوية المستخدم." });

            var created = await _attendanceService.RecordAsync(currentUserId, dto);
            return StatusCode(StatusCodes.Status201Created, new { IsSuccess = true, Data = created });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { IsSuccess = false, Message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { IsSuccess = false, Message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { IsSuccess = false, Message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { IsSuccess = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { IsSuccess = false, Message = "حدث خطأ أثناء تسجيل الحضور.", Error = ex.Message });
        }
    }

    /// <summary>
    /// جلب سجلات الحضور والإذن اليومي حسب الصلاحيات والفلاتر
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DailyAttendanceDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll(
        [FromQuery] DateTime? date = null,
        [FromQuery] int? year = null,
        [FromQuery] int? month = null,
        [FromQuery] int? branchId = null,
        [FromQuery] string? auditorId = null)
    {
        try
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(currentUserId))
                return Unauthorized(new { IsSuccess = false, Message = "تعذر التحقق من هوية المستخدم." });

            var data = await _attendanceService.GetAllAsync(currentUserId, date, year, month, branchId, auditorId);
            return Ok(new { IsSuccess = true, Data = data });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { IsSuccess = false, Message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { IsSuccess = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { IsSuccess = false, Message = "حدث خطأ أثناء جلب سجلات الحضور.", Error = ex.Message });
        }
    }
}
