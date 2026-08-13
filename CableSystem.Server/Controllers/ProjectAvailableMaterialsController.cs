using Microsoft.AspNetCore.Mvc;
using CableSystem.Server.DTO;
using CableSystem.Server.Services;

namespace CableSystem.Server.Controllers
{
    [ApiController]
    [Route("api/ProjectAvailableMaterials")]
    public class ProjectAvailableMaterialsController : ControllerBase
    {
        private readonly IProjectAvailableMaterialsService _availableMaterialsService;

        public ProjectAvailableMaterialsController(IProjectAvailableMaterialsService availableMaterialsService)
        {
            _availableMaterialsService = availableMaterialsService;
        }

        [HttpGet("project/{projectId}")]
        public async Task<ActionResult<IEnumerable<ProjectAvailableMaterialDto>>> GetProjectMaterials(int projectId)
        {
            var result = await _availableMaterialsService.GetAvailableMaterialsByProjectIdAsync(projectId);
            return Ok(result);
        }

        [HttpPost("save-batch")]
        public async Task<IActionResult> SaveProjectMaterialsBatch([FromBody] List<ProjectAvailableMaterialDto> dtos)
        {
            if (dtos == null || !dtos.Any())
            {
                return BadRequest("Список материалов для сохранения пуст.");
            }

            try
            {
                var success = await _availableMaterialsService.SaveAvailableMaterialsBatchAsync(dtos);
                if (!success.IsSuccess) return BadRequest("Не удалось сохранить материалы.");

                return Ok(new { message = "Материалы проекта успешно обновлены." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Внутренняя ошибка сервера при сохранении: {ex.Message}");
            }
        }
    }
}
