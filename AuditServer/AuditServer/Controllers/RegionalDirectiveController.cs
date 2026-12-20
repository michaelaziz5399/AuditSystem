using AuditServer.DataBase.Dtos.RegionalDirectiveDto;
using AuditServer.Services.RegionalDirectiveServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AuditServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionalDirectiveController(IRegionalDirectiveRepo _service) : ControllerBase
    {
        /// <summary>
        /// جلب قائمة مختصرة بالتكليفات الإقليمية
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<RegionalDirectiveSummaryDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] int? regionId = null)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
                var result = await _service.GetAllAsync(userId, regionId);
                return Ok(new { IsSuccess = true, Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { IsSuccess = false, Message = "حدث خطأ أثناء جلب التكليفات الإقليمية.", Error = ex.Message });
            }
        }

        /// <summary>
        /// جلب تفاصيل تكليف إقليمي محدد مع المهمات الفرعية التابعة له
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(RegionalDirectiveDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { IsSuccess = false, Message = "معرف التكليف غير صالح." });

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
                var result = await _service.GetByIdAsync(id, userId);

                if (result == null)
                    return NotFound(new { IsSuccess = false, Message = "التكليف الإقليمي غير موجود." });

                return Ok(new { IsSuccess = true, Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { IsSuccess = false, Message = "حدث خطأ أثناء جلب تفاصيل التكليف.", Error = ex.Message });
            }
        }

        /// <summary>
        /// إنشاء تكليف إقليمي جديد
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(RegionalDirectiveDetailsDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Create([FromBody] CreateRegionalDirectiveDto dto)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
                var created = await _service.CreateAsync(dto, userId);

                return CreatedAtAction(nameof(GetById), new { id = created.Id },
                    new { IsSuccess = true, Data = created });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { IsSuccess = false, Message = ex.Message });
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
                    new { IsSuccess = false, Message = "حدث خطأ أثناء إنشاء التكليف الإقليمي.", Error = ex.Message });
            }
        }

        /// <summary>
        /// تعديل تكليف إقليمي قائم
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(RegionalDirectiveDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateRegionalDirectiveDto dto)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { IsSuccess = false, Message = "معرف التكليف غير صالح." });

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
                var updated = await _service.UpdateAsync(id, dto, userId);

                if (updated == null)
                    return NotFound(new { IsSuccess = false, Message = "التكليف الإقليمي غير موجود." });

                return Ok(new { IsSuccess = true, Data = updated });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { IsSuccess = false, Message = ex.Message });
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
                    new { IsSuccess = false, Message = "حدث خطأ أثناء تحديث التكليف الإقليمي.", Error = ex.Message });
            }
        }

        /// <summary>
        /// حذف تكليف إقليمي غير مرتبط بمهام فرعية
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
                    return BadRequest(new { IsSuccess = false, Message = "معرف التكليف غير صالح." });

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
                var deleted = await _service.DeleteAsync(id, userId);

                if (!deleted)
                    return NotFound(new { IsSuccess = false, Message = "التكليف الإقليمي غير موجود." });

                return Ok(new { IsSuccess = true, Message = "تم حذف التكليف الإقليمي بنجاح." });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { IsSuccess = false, Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { IsSuccess = false, Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { IsSuccess = false, Message = "حدث خطأ أثناء حذف التكليف الإقليمي.", Error = ex.Message });
            }
        }
    }
}
