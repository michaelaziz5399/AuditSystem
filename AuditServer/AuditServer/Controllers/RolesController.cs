using AuditServer.DataBase.Dtos.RoleDtos;
using AuditServer.Services.RoleServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditServer.Controllers;

/// <summary>
/// نقاط الوصول الخاصة بإدارة الأدوار الوظيفية
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "AuditManager,SubDepartmentManager")]
public class RolesController(IRoleRepo _roleService) : ControllerBase
{
    /// <summary>
    /// جلب قائمة الأدوار الوظيفية
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<RoleDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] string? searchTerm = null)
    {
        try
        {
            var data = await _roleService.GetAllAsync(searchTerm);
            return Ok(new { IsSuccess = true, Data = data });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { IsSuccess = false, Message = "حدث خطأ أثناء جلب الأدوار.", Error = ex.Message });
        }
    }

    /// <summary>
    /// جلب دور محدد حسب المعرف
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(RoleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return BadRequest(new { IsSuccess = false, Message = "معرف الدور غير صالح." });

        var data = await _roleService.GetByIdAsync(id);
        if (data == null)
            return NotFound(new { IsSuccess = false, Message = "الدور غير موجود." });

        return Ok(new { IsSuccess = true, Data = data });
    }

    /// <summary>
    /// إنشاء دور وظيفي جديد
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(RoleDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] SaveRoleDto dto)
    {
        try
        {
            var created = await _roleService.CreateAsync(dto);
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
                new { IsSuccess = false, Message = "حدث خطأ أثناء إنشاء الدور.", Error = ex.Message });
        }
    }

    /// <summary>
    /// تعديل اسم دور وظيفي قائم
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(RoleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(string id, [FromBody] SaveRoleDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest(new { IsSuccess = false, Message = "معرف الدور غير صالح." });

            var updated = await _roleService.UpdateAsync(id, dto);
            if (updated == null)
                return NotFound(new { IsSuccess = false, Message = "الدور غير موجود." });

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
                new { IsSuccess = false, Message = "حدث خطأ أثناء تعديل الدور.", Error = ex.Message });
        }
    }

    /// <summary>
    /// حذف دور غير مرتبط بمستخدمين
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string id)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest(new { IsSuccess = false, Message = "معرف الدور غير صالح." });

            var deleted = await _roleService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { IsSuccess = false, Message = "الدور غير موجود." });

            return Ok(new { IsSuccess = true, Message = "تم حذف الدور بنجاح." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { IsSuccess = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { IsSuccess = false, Message = "حدث خطأ أثناء حذف الدور.", Error = ex.Message });
        }
    }
}
