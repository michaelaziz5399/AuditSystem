#region using
    using AuditServer.DataBase.Dtos.DelegationDtos;
    using AuditServer.DataBase.Enums;
    using AuditServer.Services.DelegationService;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Security.Claims;
#endregion

namespace AuditServer.Controllers;

/// <summary>
/// نقاط الوصول الخاصة بإدارة الانتدابات المؤقتة للمراجعين بين الأقاليم
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,AuditManager,SubDepartmentManager")]
public class DelegationsController(IDelegationRepo _delegationService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DelegationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? targetRegionId = null,
        [FromQuery] string? delegateeId = null,
        [FromQuery] DelegationStatus? status = null)
    {
        try
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(currentUserId))
                return Unauthorized(new { IsSuccess = false, Message = "تعذر التحقق من هوية المستخدم." });

            var data = await _delegationService.GetAllAsync(currentUserId, targetRegionId, delegateeId, status);
            return Ok(new { IsSuccess = true, Data = data });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { IsSuccess = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { IsSuccess = false, Message = "حدث خطأ أثناء جلب الانتدابات.", Error = ex.Message });
        }
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(DelegationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0)
            return BadRequest(new { IsSuccess = false, Message = "معرف الانتداب غير صالح." });

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(currentUserId))
            return Unauthorized(new { IsSuccess = false, Message = "تعذر التحقق من هوية المستخدم." });

        var item = await _delegationService.GetByIdAsync(id, currentUserId);
        if (item == null)
            return NotFound(new { IsSuccess = false, Message = "الانتداب غير موجود." });

        return Ok(new { IsSuccess = true, Data = item });
    }

    [HttpPost]
    [ProducesResponseType(typeof(DelegationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] SaveDelegationDto dto)
    {
        try
        {
            var delegatorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(delegatorId))
                return Unauthorized(new { IsSuccess = false, Message = "تعذر التحقق من هوية المسؤول." });

            var created = await _delegationService.CreateAsync(delegatorId, dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, new { IsSuccess = true, Data = created });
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
                new { IsSuccess = false, Message = "حدث خطأ أثناء إنشاء الانتداب.", Error = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(DelegationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] SaveDelegationDto dto)
    {
        try
        {
            if (id <= 0)
                return BadRequest(new { IsSuccess = false, Message = "معرف الانتداب غير صالح." });

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(currentUserId))
                return Unauthorized(new { IsSuccess = false, Message = "تعذر التحقق من هوية المستخدم." });

            var updated = await _delegationService.UpdateAsync(id, currentUserId, dto);
            if (updated == null)
                return NotFound(new { IsSuccess = false, Message = "الانتداب غير موجود." });

            return Ok(new { IsSuccess = true, Data = updated });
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
                new { IsSuccess = false, Message = "حدث خطأ أثناء تعديل الانتداب.", Error = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            if (id <= 0)
                return BadRequest(new { IsSuccess = false, Message = "معرف الانتداب غير صالح." });

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(currentUserId))
                return Unauthorized(new { IsSuccess = false, Message = "تعذر التحقق من هوية المستخدم." });

            var deleted = await _delegationService.DeleteAsync(id, currentUserId);
            if (!deleted)
                return NotFound(new { IsSuccess = false, Message = "الانتداب غير موجود." });

            return Ok(new { IsSuccess = true, Message = "تم حذف الانتداب بنجاح." });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { IsSuccess = false, Message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { IsSuccess = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { IsSuccess = false, Message = "حدث خطأ أثناء حذف الانتداب.", Error = ex.Message });
        }
    }

    [HttpPost("sync-statuses")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> SyncStatuses()
    {
        try
        {
            int updatedCount = await _delegationService.SyncStatusesAsync();
            return Ok(new { IsSuccess = true, UpdatedCount = updatedCount, Message = "تمت مزامنة حالات الانتدابات بنجاح." });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { IsSuccess = false, Message = "حدث خطأ أثناء مزامنة الحالات.", Error = ex.Message });
        }
    }
}
