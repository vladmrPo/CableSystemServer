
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
                    IdAvailableMaterial = r.IdAvailableMaterial,
                    IdProjectMaterial = r.IdProjectMaterialCable,
                    CalculatedLength = r.CalculatedLength,
                    CableReserveK = r.CableReserveK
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
                        RevitSegmentTag = s.RevitSegmentTag,
                        SegmentLevel = s.SegmentLevel,
                        SegmentReserveK = s.SegmentReserveK,
                        RouteMaterialId = s.RouteMaterialId,
                        FastenersRouteId = s.FastenersRouteId,
                        ProjectAvailableRouteMaterialId = s.ProjectAvailableRouteMaterialId,
                        ProjectAvailableFastenersRouteId = s.ProjectAvailableFastenersRouteId
                    });
                }
            }

            return Ok(result);
        }

        // PUT: api/cables/segment/{id}
        [HttpPut("cables/{id}")]
        public async Task<IActionResult> UpdateCable(int id, [FromBody] CableRouteDto dto)
        {
            var cable = await _context.CableRoutes.FindAsync(id);
            if (cable == null) return NotFound();

            // Обновляем только разрешенные поля
            cable.CableTag = dto.CableTag;
            //cable.IdCableMark = dto.IdCableMark; //!!!!!!ДОДЕЛАТЬ ПЕРЕДАЧУ
            cable.StartRoute = dto.StartRoute;
            cable.EndRoute = dto.EndRoute;
            cable.IdAvailableMaterial = dto.IdAvailableMaterial;
            cable.IdProjectMaterialCable = dto.IdProjectMaterial;
            cable.CalculatedLength = dto.CalculatedLength;           
            cable.CableReserveK = dto.CableReserveK;

            await _context.SaveChangesAsync();
            //return NoContent();
            return Ok(cable);
        }



        // Метод для сохранения изменений из таблицы (длина, способ прокладки)
        [HttpPut("segments/{id}")]
        public async Task<IActionResult> UpdateSegment(int id, [FromBody] CableRouteSegmentDto dto)
        {
            var segment = await _context.CableRouteSegments.FindAsync(id);
            if (segment == null) return NotFound();


            //!!!!!!!Выполнить запись этих полей через серверную часть для сохранения материалов проекта, прямо от туда записать в нужную таблицу
            //segment.RouteMaterialId = dto.RouteMaterialId;
            //segment.FastenersRouteId = dto.FastenersRouteId;

            // Обновляем только разрешенные поля
            if (segment.RevitId == null)
            {
                segment.RevitSegmentTag = dto.RevitSegmentTag;
                segment.SegmentLevel = dto.SegmentLevel;
                segment.Length = dto.Length;
                segment.LayingMethod = dto.LayingMethod;

            }

            segment.RouteMaterialId = dto.RouteMaterialId;
            segment.FastenersRouteId = dto.FastenersRouteId;
            segment.ProjectAvailableRouteMaterialId = dto.ProjectAvailableRouteMaterialId;
            segment.ProjectAvailableFastenersRouteId = dto.ProjectAvailableFastenersRouteId;
            if(dto.SegmentReserveK >= 0)
            segment.SegmentReserveK = dto.SegmentReserveK;
            else
            segment.SegmentReserveK = 0;


            
            


            await _context.SaveChangesAsync();
            //return NoContent();
            return Ok(segment);
        }

        // ГЕТТЕР НАСТРОЕК
        [HttpGet("projects/{projectId}/settings")]
        public async Task<IActionResult> GetSettings(int projectId)
        {
            // Превращаем список строк из БД в удобный словарь { "key": "value" }
            var settings = await _context.ProjectSettings
                .Where(s => s.IdProject == projectId)
                .ToDictionaryAsync(s => s.KeyParameter, s => s.ValueParameter);

            return Ok(settings); // Отдаст {} если настроек еще нет
        }

        // СОХРАНЕНИЕ НАСТРОЕК (UPSERT)
        [HttpPut("projects/{projectId}/settings")]
        public async Task<IActionResult> UpdateSetting(int projectId, [FromBody] ProjectSettingsDto dto)
        {
            var setting = await _context.ProjectSettings
                .FirstOrDefaultAsync(s => s.IdProject == projectId && s.KeyParameter == dto.KeyParameter);

            if (setting == null)
            {
                // Если в базе нет такого ключа для этого проекта — создаем
                _context.ProjectSettings.Add(new ProjectSettings
                {
                    IdProject = projectId,
                    KeyParameter = dto.KeyParameter,
                    ValueParameter = dto.ValueParameter
                });
            }
            else
            {
                // Если есть — просто обновляем значение
                setting.ValueParameter = dto.ValueParameter;
            }
            await _context.SaveChangesAsync();
            return Ok();
        }

    }
}
