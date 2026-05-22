using CableSystem.Server.Data;
using CableSystem.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CableSystem.Server.Controllers  
{
    [ApiController]
    [Route("api/objects")]
    public class ObjectsController: ControllerBase
    {
        private readonly AppDbContext _context;
        public ObjectsController(AppDbContext context) => _context = context;

        [HttpPost]
        public async Task<ActionResult<WorkObject>> Create([FromBody] WorkObject newObject)
        {
            if (newObject == null) return BadRequest("Данные объекта отсутствуют.");

            // Проверка: нет ли уже объекта с таким шифром/кодом
            bool exists = await _context.WorkObjects
                .AnyAsync(o => o.CodeObject == newObject.CodeObject);

            if (exists)
                return Conflict($"Объект с кодом {newObject.CodeObject} уже существует.");

            _context.WorkObjects.Add(newObject);
            await _context.SaveChangesAsync();

            return Ok(newObject);
        }
    }
}
