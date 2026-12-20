using AuditServer.DataBase.Dtos.RegionDtos;
using AuditServer.Services.RegionServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditServer.Controllers;

/// <summary>
/// نقاط الوصول الخاصة بإدارة الأقاليم الجغرافية
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RegionsController(IRegionRepo _regionService) : ControllerBase
{
    /// <summary>
    /// جلب قائمة الأقاليم
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? searchTerm = null)
    {
        try
        {
            var data = await _regionService.GetAllAsync(searchTerm);
            return Ok(new { IsSuccess = true, Data = data });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { IsSuccess = false, Message = "حدث خطأ أثناء جلب الأقاليم.", Error = ex.Message });
        }
    }

    /// <summary>
    /// جلب إقليم محدد حسب المعرف
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0)
            return BadRequest(new { IsSuccess = false, Message = "معرف الإقليم غير صالح." });

        var data = await _regionService.GetByIdAsync(id);
        if (data == null)
            return NotFound(new { IsSuccess = false, Message = "الإقليم غير موجود." });

        return Ok(new { IsSuccess = true, Data = data });
    }

    /// <summary>
    /// إنشاء إقليم جديد
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRegionDto dto)
    {
        try
        {
            var created = await _regionService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, new { IsSuccess = true, Data = created });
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
                new { IsSuccess = false, Message = "حدث خطأ أثناء إنشاء الإقليم.", Error = ex.Message });
        }
    }

    /// <summary>
    /// تعديل إقليم قائم
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRegionDto dto)
    {
        try
        {
            if (id <= 0)
                return BadRequest(new { IsSuccess = false, Message = "معرف الإقليم غير صالح." });

            var updated = await _regionService.UpdateAsync(id, dto);
            if (updated == null)
                return NotFound(new { IsSuccess = false, Message = "الإقليم غير موجود." });

            return Ok(new { IsSuccess = true, Data = updated });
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
                new { IsSuccess = false, Message = "حدث خطأ أثناء تعديل الإقليم.", Error = ex.Message });
        }
    }

    /// <summary>
    /// حذف إقليم غير مرتبط ببيانات تابعة
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            if (id <= 0)
                return BadRequest(new { IsSuccess = false, Message = "معرف الإقليم غير صالح." });

            var deleted = await _regionService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { IsSuccess = false, Message = "الإقليم غير موجود." });

            return Ok(new { IsSuccess = true, Message = "تم حذف الإقليم بنجاح." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { IsSuccess = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { IsSuccess = false, Message = "حدث خطأ أثناء حذف الإقليم.", Error = ex.Message });
        }
    }
}
