
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CableSystem.Server.Data;
using CableSystem.Server.Models;
using CableSystem.Server.DTO;


namespace CableSystem.Server.Controllers
{
    [ApiController]
    [Route("api/cableManager")]
    public class CableTableController: ControllerBase
    {
        private readonly AppDbContext _context;

        public CableTableController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/cables/table/5 (где 5 - id проекта)
        [HttpGet("journal/{projectId}")]
        public async Task<ActionResult<List<ICableTableItemDto>>> GetProjectTable(int projectId)
        {
            var routes = await _context.CableRoutes
                .Include(c => c.Segments)
                .Where(c => c.IdProject == projectId)
                .OrderBy(c => c.CableTag)
                .ToListAsync();

            var result = new List<ICableTableItemDto>();

            foreach (var r in routes)
            {
                // 1. Добавляем "строку-кабель"
                result.Add(new CableRouteDto
                {
                    Id = r.Id,
                    CableTag = r.CableTag,
                    StartRoute = r.StartRoute,
                    EndRoute = r.EndRoute,
                    CalculatedLength = r.CalculatedLength
                    // KReserve можно добавить в модель БД и передавать сюда
                });

                // 2. Добавляем "строки-сегменты" сразу за родителем
                foreach (var s in r.Segments.OrderBy(s => s.Id))
                {
                    result.Add(new CableRouteSegmentDto
                    {
                        Id = s.Id,
                        IdCableRoute = s.IdCableRoute,
                        CableTag = r.CableTag, // Нужно для логики JS (calculateTotal)
                        Length = s.Length,
                        LayingMethod = s.LayingMethod,
                        SegmentLevel = s.SegmentLevel
                    });
                }
            }

            return Ok(result);
        }

        // PUT: api/cables/segment/{id}
        // Метод для сохранения изменений из таблицы (длина, способ прокладки)
        [HttpPut("segments/{id}")]
        public async Task<IActionResult> UpdateSegment(int id, [FromBody] CableRouteSegmentDto dto)
        {
            var segment = await _context.CableRouteSegments.FindAsync(id);
            if (segment == null) return NotFound();

            // Обновляем только разрешенные поля
            segment.Length = dto.Length;
            segment.LayingMethod = dto.LayingMethod;
            segment.SegmentLevel = dto.SegmentLevel;

            await _context.SaveChangesAsync();
            return NoContent();
        }



    }
}
