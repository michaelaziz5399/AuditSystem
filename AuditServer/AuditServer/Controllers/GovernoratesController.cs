using AuditServer.DataBase.Dtos.GovernorateDtos;
using AuditServer.Services.GovernorateServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditServer.Controllers;


/// <summary>
/// نقاط الوصول الخاصة بإدارة المحافظات
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GovernoratesController(IGovernorateRepo _governorateService) : ControllerBase
{
    /// <summary>
    /// جلب قائمة المحافظات مع إمكانية الفلترة حسب الإقليم
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? regionId = null, [FromQuery] string? searchTerm = null)
    {
        try
        {
            var data = await _governorateService.GetAllAsync(regionId, searchTerm);
            return Ok(new { IsSuccess = true, Data = data });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { IsSuccess = false, Message = "حدث خطأ أثناء جلب المحافظات.", Error = ex.Message });
        }
    }

    /// <summary>
    /// جلب محافظة محددة حسب المعرف
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0)
            return BadRequest(new { IsSuccess = false, Message = "معرف المحافظة غير صالح." });

        var data = await _governorateService.GetByIdAsync(id);
        if (data == null)
            return NotFound(new { IsSuccess = false, Message = "المحافظة غير موجودة." });

        return Ok(new { IsSuccess = true, Data = data });
    }

    /// <summary>
    /// إنشاء محافظة جديدة
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateGovernorateDto dto)
    {
        try
        {
            var created = await _governorateService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, new { IsSuccess = true, Data = created });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { IsSuccess = false, Message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { IsSuccess = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { IsSuccess = false, Message = "حدث خطأ أثناء إنشاء المحافظة.", Error = ex.Message });
        }
    }

    /// <summary>
    /// تعديل محافظة قائمة
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateGovernorateDto dto)
    {
        try
        {
            if (id <= 0)
                return BadRequest(new { IsSuccess = false, Message = "معرف المحافظة غير صالح." });

            var updated = await _governorateService.UpdateAsync(id, dto);
            if (updated == null)
                return NotFound(new { IsSuccess = false, Message = "المحافظة غير موجودة." });

            return Ok(new { IsSuccess = true, Data = updated });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { IsSuccess = false, Message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { IsSuccess = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { IsSuccess = false, Message = "حدث خطأ أثناء تعديل المحافظة.", Error = ex.Message });
        }
    }

    /// <summary>
    /// حذف محافظة غير مرتبطة بفروع
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            if (id <= 0)
                return BadRequest(new { IsSuccess = false, Message = "معرف المحافظة غير صالح." });

            var deleted = await _governorateService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { IsSuccess = false, Message = "المحافظة غير موجودة." });

            return Ok(new { IsSuccess = true, Message = "تم حذف المحافظة بنجاح." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { IsSuccess = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { IsSuccess = false, Message = "حدث خطأ أثناء حذف المحافظة.", Error = ex.Message });
        }
    }
}