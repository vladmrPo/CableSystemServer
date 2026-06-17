using Microsoft.AspNetCore.Mvc;
using CableSystem.Server.Models;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using CableSystem.Server.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace CableSystem.Server.Controllers
{
    [ApiController]
    [Route("api/cableRoute")]
    public class CableRouteController : ControllerBase
    {
        private readonly AppDbContext _context; // Поле для работы с БД
        // Конструктор: сервер сам передаст сюда контекст при запуске
        public CableRouteController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("single")]

        public async Task<IActionResult> SyncSingleRoute(
                [FromBody] CableRoute incomingRoute,
               // [FromQuery] string currentLevel,
                [FromQuery] bool recoverBox = false)
        {
            Console.WriteLine("--> ЗАПРОС ПОЛУЧЕН!");
            if (incomingRoute == null || incomingRoute.Segments == null)
                return BadRequest("Данные кабеля или сегментов отсутствуют");

            // Важно: проверяем, пришел ли IdProject из плагина
            if (incomingRoute.IdProject <= 0)
                return BadRequest("Не указан ID проекта для привязки кабеля.");

            try
            {
                Console.WriteLine("--> Зашли в try!");

                // 2. Ищем кабель в БД
                Console.WriteLine($"--> Данные из плагина: Tag={incomingRoute.CableTag}, SegmentsCount={incomingRoute.Segments?.Count}");

                //var existingRoute = _context.CableRoutes;
                
                var existingRoute = await _context.CableRoutes
                    .Include(r => r.Segments)
                    .FirstOrDefaultAsync(r => r.CableTag.ToLower() == incomingRoute.CableTag.ToLower() && r.IdProject == incomingRoute.IdProject);

                Console.WriteLine("--> поиск кабеля в БД");
               
                if (existingRoute != null)
                {
                    // 3. Если нужно "перезаписать" уровень — удаляем старые сегменты этого уровня
                    if (recoverBox)
                    {
                        Console.WriteLine("--> зашли в перезапись кабеля в БД");

                        var newLevels = incomingRoute.Segments
                        .Select(s => s.SegmentLevel)
                        .Distinct()
                        .ToList();

                        var segmentsToRemove = existingRoute.Segments
                        .Where(s => newLevels.Contains(s.SegmentLevel))
                        .ToList();

                        Console.WriteLine("--> дошли до удаления участков кабеля в БД");

                        if (segmentsToRemove.Any())
                        {
                            _context.CableRouteSegments.RemoveRange(segmentsToRemove);
                            Console.WriteLine("--> удалили участки кабеля в БД");
                        }             

                    }

                    // 4. Добавляем новые (у которых мы уже проставили уровень в п.1)
                    foreach (var newSeg in incomingRoute.Segments)
                    {
                        Console.WriteLine("--> добавляем новые кабели");
                        existingRoute.Segments.Add(newSeg);
                        Console.WriteLine("--> кабель добавлен");
                    }
                    // Обновляем общую информацию о кабеле, если нужно (например, длину)
                    existingRoute.CalculatedLength = incomingRoute.CalculatedLength;
                }
                else
                {
                    Console.WriteLine("--> кабель в БД не найден, сохраняем весь список целиком");
                    // 5. Если кабеля нет — сохраняем весь объект целиком
                    _context.CableRoutes.Add(incomingRoute);
                }
                
                Console.WriteLine("--> дошли до сохранения изменений");
                await _context.SaveChangesAsync();
                Console.WriteLine("--> сохранили изменения");
                Console.WriteLine("--> вызвали ретарн");
                return Ok(new { message = $"Кабель {incomingRoute.CableTag} успешно обновлен" });
                
            }
            catch (Exception ex)
            {
                // InnerException часто содержит детали ошибок БД (например, нарушение ключей)
                var msg = ex.InnerException?.Message ?? ex.Message;
                return StatusCode(500, $"Ошибка БД: {msg}");
            }
        }       

        //БЛОК УДАЛЕНИЯ НАЧАЛО
               
        // 1. Удаление всего кабеля целиком
        [HttpDelete("cable/{id}")]
        public async Task<IActionResult> DeleteCable(int id)
        {
            try
            {
                // Находим кабель. Segments удалятся автоматически, если в БД настроен Cascade Delete
                var cable = await _context.CableRoutes
                    .Include(r => r.Segments)
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (cable == null) return NotFound("Кабель не найден");

                _context.CableRoutes.Remove(cable);
                await _context.SaveChangesAsync();

                return Ok(new { message = $"Кабель {cable.CableTag} и его участки удалены" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ошибка при удалении кабеля: {ex.Message}");
            }
        }

        // 2. Удаление отдельного сегмента (участка)
        [HttpDelete("segment/{segmentId}")]
        public async Task<IActionResult> DeleteSegment(int segmentId)
        {
            try
            {
                var segment = await _context.CableRouteSegments.FindAsync(segmentId);
                if (segment == null) return NotFound("Участок не найден");

                _context.CableRouteSegments.Remove(segment);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Участок успешно удален" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ошибка при удалении участка: {ex.Message}");
            }
        }

        // 3. Полная очистка списка (все кабели конкретного проекта)
        [HttpDelete("project/{projectId}/clear")]
        public async Task<IActionResult> ClearProject(int projectId)
        {
            try
            {
                var cables = _context.CableRoutes.Where(r => r.IdProject == projectId);

                if (!await cables.AnyAsync())
                    return Ok(new { message = "Список и так пуст" });

                _context.CableRoutes.RemoveRange(cables);
                await _context.SaveChangesAsync();

                return Ok(new { message = $"Все данные по проекту {projectId} удалены" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ошибка при очистке проекта: {ex.Message}");
            }
        }

        //БЛОК УДАЛЕНИЯ КОНЕЦ

    }
}
