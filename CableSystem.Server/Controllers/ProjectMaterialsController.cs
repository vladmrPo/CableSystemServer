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
                var success = await _projectMaterialsService.SaveProjectMaterialAsync(dto);
                if (!success) return BadRequest("Не удалось записать материал");

                return Ok(new { message = "Материал успешно записан/обновлен" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Внутренняя ошибка сервера при сохранении: {ex.Message}");
            }

        }



    }
}
