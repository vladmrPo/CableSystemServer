using CableSystem.Server.Data;
using CableSystem.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CableSystem.Server.Controllers
{
    [ApiController]
    [Route("api/projects")]
    public class ProjectsController: ControllerBase
    {
        private readonly AppDbContext _context;
        public ProjectsController(AppDbContext context) => _context = context;

        [HttpPost]
        public async Task<ActionResult<WorkProject>> Create([FromBody] WorkProject newProject)
        {
            if (newProject == null) return BadRequest("Данные проекта отсутствуют.");

            // 1. Проверка: Выбран ли родительский объект (id_work_object)
            if (newProject.IdWorkObject <= 0)
                return BadRequest("Не указан ID родительского объекта.");

            // 2. Проверка: Существует ли такой объект в БД вообще
            var parentObject = await _context.WorkObjects
                .AnyAsync(o => o.Id == newProject.IdWorkObject);

            if (!parentObject)
                return NotFound("Родительский объект не найден в базе данных.");

            // 3. Проверка: Нет ли в ЭТОМ объекте проекта с такой же маркой (Discipline)
            bool duplicateDiscipline = await _context.WorkProjects
                .AnyAsync(p => p.IdWorkObject == newProject.IdWorkObject
                            && p.Discipline == newProject.Discipline);

            if (duplicateDiscipline)
                return Conflict($"В этом объекте уже есть проект с маркой {newProject.Discipline}.");

            _context.WorkProjects.Add(newProject);
            await _context.SaveChangesAsync();

            return Ok(newProject);
        }

    }
}
