using AuditServer.DataBase.Dtos.DepartmentDtos;
using AuditServer.Services.DepartmentServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditServer.Controllers;

/// <summary>
/// نقاط الوصول الخاصة بإدارة الإدارات الرئيسية والأقسام الفرعية
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "AuditManager")]
public class DepartmentsController(IDepartmentRepo _departmentService) : ControllerBase
{
    /// <summary>
    /// جلب قائمة الإدارات أو الأقسام الفرعية
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DepartmentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? parentDepartmentId = null,
        [FromQuery] bool onlyRootDepartments = false,
        [FromQuery] string? searchTerm = null)
    {
        try
        {
            var data = await _departmentService.GetAllAsync(parentDepartmentId, onlyRootDepartments, searchTerm);
            return Ok(new { IsSuccess = true, Data = data });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { IsSuccess = false, Message = "حدث خطأ أثناء جلب الإدارات.", Error = ex.Message });
        }
    }

    /// <summary>
    /// جلب إدارة محددة حسب المعرف
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(DepartmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0)
            return BadRequest(new { IsSuccess = false, Message = "معرف الإدارة غير صالح." });

        var data = await _departmentService.GetByIdAsync(id);
        if (data == null)
            return NotFound(new { IsSuccess = false, Message = "الإدارة غير موجودة." });

        return Ok(new { IsSuccess = true, Data = data });
    }

    /// <summary>
    /// إنشاء إدارة أو قسم فرعي جديد (يتطلب صلاحية مدير مراجعة أو مدير إدارة فرعية)
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(DepartmentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create([FromBody] CreateDepartmentDto dto)
    {
        try
        {
            var created = await _departmentService.CreateAsync(dto);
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
                new { IsSuccess = false, Message = "حدث خطأ أثناء إنشاء الإدارة.", Error = ex.Message });
        }
    }

    /// <summary>
    /// تعديل إدارة أو قسم فرعي قائم (يتطلب صلاحية مدير مراجعة أو مدير إدارة فرعية)
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(DepartmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] CreateDepartmentDto dto)
    {
        try
        {
            if (id <= 0)
                return BadRequest(new { IsSuccess = false, Message = "معرف الإدارة غير صالح." });

            var updated = await _departmentService.UpdateAsync(id, dto);
            if (updated == null)
                return NotFound(new { IsSuccess = false, Message = "الإدارة غير موجودة." });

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
                new { IsSuccess = false, Message = "حدث خطأ أثناء تعديل الإدارة.", Error = ex.Message });
        }
    }

    /// <summary>
    /// حذف إدارة غير مرتبطة بأقسام فرعية أو مستخدمين (يتطلب صلاحية مدير مراجعة أو مدير إدارة فرعية)
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            if (id <= 0)
                return BadRequest(new { IsSuccess = false, Message = "معرف الإدارة غير صالح." });

            var deleted = await _departmentService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { IsSuccess = false, Message = "الإدارة غير موجودة." });

            return Ok(new { IsSuccess = true, Message = "تم حذف الإدارة بنجاح." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { IsSuccess = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { IsSuccess = false, Message = "حدث خطأ أثناء حذف الإدارة.", Error = ex.Message });
        }
    }
}