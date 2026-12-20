using AuditServer.DataBase.Dtos.BranchDtos;
using AuditServer.Services.BranchService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditServer.Controllers;

/// <summary>
/// نقاط الوصول الخاصة بإدارة الفروع الجغرافية وإحداثيات الحضور
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BranchesController(IBranchRepo _branchService) : ControllerBase
{
    /// <summary>
    /// جلب قائمة الفروع مع دعم الفلترة حسب المحافظة أو الإقليم أو البحث
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? governorateId = null,
        [FromQuery] int? regionId = null,
        [FromQuery] string? searchTerm = null)
    {
        try
        {
            var data = await _branchService.GetAllAsync(governorateId, regionId, searchTerm);
            return Ok(new { IsSuccess = true, Data = data });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { IsSuccess = false, Message = "حدث خطأ أثناء جلب الفروع.", Error = ex.Message });
        }
    }

    /// <summary>
    /// جلب فرع محدد حسب المعرف
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0)
            return BadRequest(new { IsSuccess = false, Message = "معرف الفرع غير صالح." });

        var data = await _branchService.GetByIdAsync(id);
        if (data == null)
            return NotFound(new { IsSuccess = false, Message = "الفرع غير موجود." });

        return Ok(new { IsSuccess = true, Data = data });
    }

    /// <summary>
    /// إنشاء فرع جديد
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBranchDto dto)
    {
        try
        {
            var created = await _branchService.CreateAsync(dto);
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
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { IsSuccess = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { IsSuccess = false, Message = "حدث خطأ أثناء إنشاء الفرع.", Error = ex.Message });
        }
    }

    /// <summary>
    /// تعديل فرع قائم
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBranchDto dto)
    {
        try
        {
            if (id <= 0)
                return BadRequest(new { IsSuccess = false, Message = "معرف الفرع غير صالح." });

            var updated = await _branchService.UpdateAsync(id, dto);
            if (updated == null)
                return NotFound(new { IsSuccess = false, Message = "الفرع غير موجود." });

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
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { IsSuccess = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { IsSuccess = false, Message = "حدث خطأ أثناء تعديل الفرع.", Error = ex.Message });
        }
    }

    /// <summary>
    /// حذف فرع غير مرتبط بمهام أو مسؤولي تشغيل
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            if (id <= 0)
                return BadRequest(new { IsSuccess = false, Message = "معرف الفرع غير صالح." });

            var deleted = await _branchService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { IsSuccess = false, Message = "الفرع غير موجود." });

            return Ok(new { IsSuccess = true, Message = "تم حذف الفرع بنجاح." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { IsSuccess = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { IsSuccess = false, Message = "حدث خطأ أثناء حذف الفرع.", Error = ex.Message });
        }
    }
}
