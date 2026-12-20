using AuditServer.DataBase.Dtos.AuditorDtos;
using AuditServer.Services.AuditorService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AuditServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AuditorsController(IAuditorRepo _auditorRepo): ControllerBase
    {
        /// <summary>
        /// جلب قائمة المراجعين مع دعم البحث، الدور، الإقليم، المنتدبين، المهمة، والترقيم
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<AuditorResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAll([FromQuery] AuditorFilterDto filter)
        {
            try
            {
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrWhiteSpace(currentUserId))
                    return Unauthorized(new { IsSuccess = false, Message = "تعذر التحقق من هوية المستخدم الحالي." });

                var auditors = await _auditorRepo.GetAllAuditorsAsync(currentUserId, filter);

                return Ok(new
                {
                    IsSuccess = true,
                    Data = auditors
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { IsSuccess = false, Message = "حدث خطأ أثناء جلب قائمة المراجعين.", Error = ex.Message });
            }
        }

        // 2. جلب مراجع معين بالتفصيل عبر الـ ID
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(AuditorDetailsResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAuditorById(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                {
                    return BadRequest(new { IsSuccess = false, Message = "معرف المراجع غير صالح." });
                }

                var auditor = await _auditorRepo.GetAuditorByIdAsync(id);
                if (auditor == null)
                {
                    return NotFound(new { IsSuccess = false, Message = "المراجع غير موجود." });
                }

                return Ok(new { IsSuccess = true, Data = auditor });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { IsSuccess = false, Message = "حدث خطأ أثناء جلب بيانات المراجع.", Error = ex.Message });
            }
        }

        // 3. تعديل بيانات المراجع
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateAuditor(string id, [FromBody] UpdateAuditorDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (id != dto.Id)
                {
                    return BadRequest(new { IsSuccess = false, Message = "معرف المراجع في الرابط لا يتطابق مع البيانات المرسلة." });
                }

                var result = await _auditorRepo.UpdateAuditorAsync(id, dto);
                if (!result)
                {
                    return NotFound(new { IsSuccess = false, Message = "المراجع غير موجود أو حدث خطأ أثناء التحديث." });
                }

                return Ok(new { IsSuccess = true, Message = "تم تحديث بيانات المراجع بنجاح." });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { IsSuccess = false, Message = "حدث خطأ أثناء تحديث بيانات المراجع.", Error = ex.Message });
            }
        }

        // 4. تفعيل أو إلغاء تفعيل حساب المراجع (Toggle Active)
        [HttpPatch("{id}/toggle-active")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ToggleActiveStatus(string id)
        {
            try
            {
                var result = await _auditorRepo.ToggleActiveStatusAsync(id);
                if (!result)
                {
                    return NotFound(new { IsSuccess = false, Message = "المراجع غير موجود." });
                }

                return Ok(new { IsSuccess = true, Message = "تم تغيير حالة تفعيل المراجع بنجاح." });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { IsSuccess = false, Message = "حدث خطأ أثناء تغيير حالة المراجع.", Error = ex.Message });
            }
        }

        // 5. الحذف الآمن للمراجع
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteAuditorSafely(string id)
        {
            try
            {
                var (success, message) = await _auditorRepo.DeleteAuditorSafelyAsync(id);
                if (!success)
                {
                    return BadRequest(new { IsSuccess = false, Message = message });
                }

                return Ok(new { IsSuccess = true, Message = message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { IsSuccess = false, Message = "حدث خطأ غير متوقع أثناء محاولة حذف المراجع.", Error = ex.Message });
            }
        }
    }
}
