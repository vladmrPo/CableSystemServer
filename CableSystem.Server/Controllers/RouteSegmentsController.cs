using CableSystem.Server.Data;
using CableSystem.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;


namespace CableSystem.Server.Controllers
{
    [ApiController]
    [Route("api/routeSegment")]
    public class RouteSegmentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RouteSegmentsController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult> PostRouteSegments([FromBody] List<RouteSegment> incomingRouteSegments) //System.Text.Json.JsonElement rawJson, 
        {
            Console.WriteLine("Запрос получен");
            Console.WriteLine($"Количество распознанных сегментов: {incomingRouteSegments?.Count ?? -1}");
            Console.WriteLine("Сырой JSON получен:");
            //Console.WriteLine(rawJson.GetRawText());
            if (incomingRouteSegments==null || !incomingRouteSegments.Any())  //incomingRouteSegments.Count==0)
            {
                Console.WriteLine("зашли в первый if данные не получены");
                return BadRequest("Данные не получены");
            }
            // 1. Берем ProjectId из первого элемента (предполагаем, что вся пачка из одного проекта)
            Console.WriteLine("1й if проскочили, данные получили");
            var currentProjectId = incomingRouteSegments.First().ProjectId;
            Console.WriteLine("Берем ProjectId");
            // Проверяем, существует ли вообще такой проект в БД
            var projectExists = await _context.WorkProjects.AnyAsync(p => p.Id == currentProjectId);

            if (!projectExists)
            {
                return BadRequest($"Проект с ID {currentProjectId} не найден в базе данных.");
            }

            try
            {
                // 2. ЗАГРУЖАЕМ ВСЕ СУЩЕСТВУЮЩИЕ GUID этого проекта в память (Один запрос к БД)
                // Это позволит нам не дергать базу внутри цикла.
                // Загружаем только те сегменты, у которых ЕСТЬ RevitId.
                // Те, у которых его нет (созданные через веб), нам для синхронизации с плагином не нужны.
                var existingSegments = await _context.RouteSegments
                    .Where(s => s.ProjectId == currentProjectId && s.RevitId != null)
                    .ToDictionaryAsync(s => s.RevitId!); // '!' сообщает компилятору, что мы отфильт

                /*
                var existingSegments = await _context.RouteSegments
                    .Where(s => s.ProjectId == currentProjectId)
                    .ToDictionaryAsync(s => s.RevitId);
                */
                // 1. Присваиваем ProjectId, если плагин его не прислал (опционально)
                // Или проверяем, что все сегменты относятся к одному проекту

                // 2. Логика обработки: либо просто добавляем, либо обновляем существующие
                foreach (var segment in incomingRouteSegments)
                {
                    /*
                    // 2. Ищем сегмент, который совпадает И по GUID, И по ProjectId
                    var existing = await _context.RouteSegments
               .FirstOrDefaultAsync(s => s.RevitId == segment.RevitId
                                      && s.ProjectId == currentProjectId);
                    */


                    if (existingSegments.TryGetValue(segment.RevitId, out var existing))
                    {
                        // Обновляем данные
                        existing.Length = segment.Length;
                        existing.SegmentIndex = segment.SegmentIndex;
                        existing.LayingMethod = segment.LayingMethod;
                        existing.SegmentLevel = segment.SegmentLevel;
                        existing.ProjectId = segment.ProjectId;
                        //_context.RouteSegments.Update(existing); //не вызываем Update() здесь, EF сам увидит изменения
                    }
                    else
                    {
                        // Если такого сегмента в ЭТОМ проекте нет — добавляем
                        // Явно принуждаем использовать ID текущего проверенного проекта
                        // Помечаем новый объект на добавление
                        segment.ProjectId = currentProjectId;
                        // Добавляем новый
                        _context.RouteSegments.Add(segment);
                    }
                }

                // 3. ОТПРАВЛЯЕМ ВСЁ ОДНИМ ПАКЕТОМ (Один запрос к БД)
                // EF Core сам создаст одну транзакцию на все INSERT и UPDATE
                await _context.SaveChangesAsync();
                return Ok(new { count = incomingRouteSegments.Count, message = "Данные успешно сохранены" });
            }
            catch (Exception ex)
            {
                // Логируем ошибку
                return StatusCode(500, $"Ошибка при сохранении: {ex.Message}");
            }
            //Console.WriteLine($"Получено сегментов трассы из Revit: {incomingRouteSegments.Count}");
            //return Ok(new { message = "Данные успешно приняты сервером!" });
        }
    }
}
