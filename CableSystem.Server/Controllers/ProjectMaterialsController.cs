using CableSystem.Server.Data;
using CableSystem.Server.Services;
using Microsoft.AspNetCore.Mvc;
using CableSystem.Server.DTO;

namespace CableSystem.Server.Controllers
{
    [ApiController]
    [Route("api/projectMaterials")]
    public class ProjectMaterialsController : ControllerBase
    {
        private readonly IProjectMaterialsService _projectMaterialsService;
       
        public ProjectMaterialsController(IProjectMaterialsService projectMaterialsService)
        {
            _projectMaterialsService = projectMaterialsService; 
        }

        [HttpPost("saveSingle")]
        public async Task<IActionResult> SaveProjectMaterial(ProjectAvailableMaterialDto dto)
        {
            if (dto == null)
                return BadRequest("Переданный материал для сохранения пуст.");

            try
            {
                var savedId = await _projectMaterialsService.SaveProjectMaterialAsync(dto);
                if (!(savedId>0)) return BadRequest("Не удалось записать материал");

                return Ok(new {IdProjectMaterial = savedId, message = "Материал успешно записан/обновлен" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Внутренняя ошибка сервера при сохранении: {ex.Message}");
            }
        }

        [HttpPost("saveBatch")]
        public async Task<IActionResult> SaveProjectMaterialsBatch([FromBody] List<ProjectAvailableMaterialDto> dtos)
        {
            if (dtos == null)
                return BadRequest("Переданный список материалов для сохранения пуст.");

            try
            {
                await _projectMaterialsService.SaveProjectMaterialsBatchAsync(dtos);
               
                return Ok(new { message = "Материалы успешно обновлены" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Внутренняя ошибка сервера при сохранении: {ex.Message}");
            }
        }

        [HttpDelete("deleteSingle/{id}")]
        public async Task<IActionResult> DeleteProjectMaterial(int id)
        {
            try
            {
                var deletedId = await _projectMaterialsService.DeleteProjectMaterialAsync(id);
                if (!(deletedId > 0)) return BadRequest("Не удалось удалить материал");

                return Ok(new { message = "Материал успешно удален" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Внутренняя ошибка сервера при удалении: {ex.Message}");
            }
        }
    }
}
