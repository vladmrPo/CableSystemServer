using CableSystem.Server.Data;
using CableSystem.Server.Models;
using Microsoft.AspNetCore.Mvc;

namespace CableSystem.Server.Controllers
{
    [ApiController]
    [Route("api/cableRouteSegment")]
    public class CableRouteSegmentsController : ControllerBase
    {
        private readonly AppDbContext _context; // Поле для работы с БД
        // Конструктор: сервер сам передаст сюда контекст при запуске
        public CableRouteSegmentsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult ReceiveCableRouteSegments([FromBody] List<CableRouteSegment> incomingCableRouteSegments)
        {
            if (incomingCableRouteSegments == null || incomingCableRouteSegments.Count == 0)
            {
                return BadRequest("Данные не получены");
            }
            Console.WriteLine($"Получено сегментов кабеля из Revit: {incomingCableRouteSegments.Count}");

            try
            {
                // 1. Добавляем весь список в очередь на запись
                _context.CableRouteSegments.AddRange(incomingCableRouteSegments);
                // 2. Выполняем физическую запись в PostgreSQL
                _context.SaveChanges();

                Console.WriteLine($"Успешно записано в БД: {incomingCableRouteSegments.Count} участков кабелей.");
                return Ok(new { message = "Данные успешно сохранены в базе данных!" });

            }
            catch (Exception ex)
            {
                // Если в БД не те типы данных или нет связи — упадет сюда
                return StatusCode(500, $"Ошибка при записи в БД: {ex.Message}");
            }
            
        }
    }
}
