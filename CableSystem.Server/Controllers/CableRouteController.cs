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
        /*
        public IActionResult SyncSingleRoute(
            [FromBody] CableRoute incomingRoute,
            [FromQuery] string currentLevel,
            [FromQuery] bool recoverBox = false)*/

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
                // 1. Сначала прописываем уровень во все входящие сегменты
                // Чтобы в БД они ушли с правильным значением уровня
                /*
                foreach (var seg in incomingRoute.Segments)
                {
                    Console.WriteLine("--> Зашли в присваивание уровня сегментам!");
                    seg.SegmentLevel = currentLevel;
                }
                Console.WriteLine("--> уровни сегментам присвоили");
                */
                // 2. Ищем кабель в БД
                Console.WriteLine($"--> Данные из плагина: Tag={incomingRoute.CableTag}, SegmentsCount={incomingRoute.Segments?.Count}");

                //var existingRoute = _context.CableRoutes;
                
                var existingRoute = await _context.CableRoutes
                    .Include(r => r.Segments)
                    .FirstOrDefaultAsync(r => r.CableTag.ToLower() == incomingRoute.CableTag.ToLower() && r.IdProject == incomingRoute.IdProject);
                /*
                try
                {
                    Console.WriteLine("--> Тест модели CableRoute...");
                    var test1 = _context.Model.FindEntityType(typeof(CableRoute));
                    Console.WriteLine("--> CableRoute OK");

                    Console.WriteLine("--> Тест модели CableRouteSegment...");
                    var test2 = _context.Model.FindEntityType(typeof(CableRouteSegment));
                    Console.WriteLine("--> CableRouteSegment OK");
                    // Используем простой SQL запрос через EF, чтобы проверить вообще связь с этой таблицей
                    var count = _context.CableRoutes.Count();
                    Console.WriteLine($"--> В таблице сейчас записей: {count}");

                    var tagToFind = incomingRoute.CableTag;
                    //var existingRoute = _context.CableRoutes
                    existingRoute
                        .FirstOrDefault(r => r.CableTag == tagToFind);

                    Console.WriteLine("--> Поиск завершен без ошибок");
                    
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"--> Ошибка внутри поиска: {ex.Message}");
                    throw; // Пробросим дальше в твой общий catch
                }
                */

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
        /*
        public IActionResult RecieveCableRoutes([FromBody] List<CableRoute> incomingCableRoutes)
        {
            if(incomingCableRoutes==null||incomingCableRoutes.Count==0)
            {
                return BadRequest("Данные не получены");
            }
            Console.WriteLine($"Получено кабелей из Revit: {incomingCableRoutes.Count}");
                        
            try
            {
                // 1. Добавляем весь список в очередь на запись
                _context.CableRoutes.AddRange(incomingCableRoutes);

                // 2. Выполняем физическую запись в PostgreSQL
                _context.SaveChanges();

                Console.WriteLine($"Успешно записано в БД: {incomingCableRoutes.Count} кабелей.");
                return Ok(new { message = "Данные успешно сохранены в базе данных!" });
            }
            catch (Exception ex)
            {
                // Если в БД не те типы данных или нет связи — упадет сюда
                return StatusCode(500, $"Ошибка при записи в БД: {ex.Message}");
            }            
        }
        */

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
