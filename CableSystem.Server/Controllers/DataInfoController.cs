using CableSystem.Server.Data;
using CableSystem.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CableSystem.Server.Controllers
{
    [ApiController]
    [Route("api")]
    public class DataInfoController: ControllerBase
    {
        private readonly AppDbContext _context;
        public DataInfoController(AppDbContext context) => _context = context;

        // GET: api/objects
        [HttpGet("objects")]
        public async Task<ActionResult<IEnumerable<WorkObject>>> GetObjects()
        {
            // Просто возвращаем список всех объектов из таблицы
            var objects = await _context.WorkObjects.ToListAsync();
            return Ok(objects);
        }

        // GET: api/projects?objectId=5
        [HttpGet("projects")]
        public async Task<ActionResult<IEnumerable<WorkProject>>> GetProjects(int objectId)
        {
            // Фильтруем проекты по ID объекта и возвращаем их как есть
            var projects = await _context.WorkProjects
                .Where(p => p.IdWorkObject == objectId)
                .ToListAsync();
            return Ok(projects);
        }
    }
}
