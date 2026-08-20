using CableSystem.Server.Data;
using CableSystem.Server.Models;
using CableSystem.Server.Services;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

//ПОДПРАВИТЬ ВСЕ ПЕРЕМЕННЫЕ. СИНХРОНИЗИРОВАТЬ С ПРОЕКТОМ!!!!!!!!!!!!!!!!!! 2026/04/09 - контроллер поправил исходя из существующих данных, надо доделать принятие проекта по которому выгружать данные

namespace CableSystem.Server.Controllers
{
    [ApiController]
    [Route("api/export")]
    public class ExportController:ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IExportExcelReport2Service _excelService;

        /*
        public ExportController(AppDbContext context)
        {
            _context = context;
        }
        */

        public ExportController(AppDbContext context, IExportExcelReport2Service excelService)
        {
            _context = context;
            _excelService = excelService; // Инициализируем наш сервис
        }

        [HttpGet("excel/byProject")] //переименовать!!!!!!!!!!!!!!!!!!
        public async Task<IActionResult> ExportToExcel(int projectId, [FromQuery] string mode = "full")
        {
            
            // 1.Загружаем данные
            var cables = await _context.CableRoutes
                .Include(r => r.Segments)
                .Where(r => r.IdProject == projectId)
                .AsNoTracking()
                .ToListAsync();

            // 2. ЗАГРУЖАЕМ ДАННЫЕ ИЗ НОВОЙ ТАБЛИЦЫ (ваши route_segments)
            var routeSegments = await _context.RouteSegments
                .Where(s => s.ProjectId == projectId)
                .OrderBy(s => s.SegmentLevel)
                .ThenBy(s=>s.SegmentIndex)
                .AsNoTracking()
                .ToListAsync();

            var fullSegments = await _context.VFullSegmentList
                .Where(s => s.IdProject == projectId)  
                .OrderBy(s=>s.CableTag)
                .ThenBy(s=>s.Id)
                .AsNoTracking()
                .ToListAsync();

            var projectSettings = await _context.ProjectSettings
                .Where(p => p.IdProject == projectId)
                .AsNoTracking()
                .ToListAsync();

            var projectMaterials = await _context.VProjectMaterialsSummary
                .Where(m => m.IdProject ==  projectId)
                .AsNoTracking()
                .ToListAsync();

            var projSettings = projectSettings.FirstOrDefault(p => p.KeyParameter == "globalCableK");

            double globalCableK = 1.0;
            if(projSettings != null && double.TryParse(projSettings.ValueParameter, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsedValue))
                globalCableK = parsedValue;

            if (!cables.Any()) 
                return NotFound("Данные для экспорта не найдены.");

            if(!fullSegments.Any())
                return NotFound("Данные для сегментов экспорта не найдены.");

            var workProject = await _context.WorkProjects
            .FirstOrDefaultAsync(p => p.Id == projectId);

            if (workProject == null) return NotFound("Проект не найден.");

            var workObject = await _context.WorkObjects
            .FirstOrDefaultAsync(o => o.Id == workProject.IdWorkObject);

            string objCode = workObject?.CodeObject ?? "???-???-??";
            string discipline = workProject.Discipline?? "??";
            string projectTitle = $"{objCode}.{discipline}";

            // 2. Создаем книгу
            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("КЖ_стар");


                // 3. Выбираем режим выгрузки
                switch(mode.ToLower())
                {
                    case "onlycables":
                        BuildCablesOnly(ws, cables);
                        break;
                    case "onlysegments":
                        BuildSegmentsOnly(ws, cables);
                        break;
                    default:
                        BuildFullReport(ws, cables, projectTitle);                        
                        break;
                }

                // НОВЫЙ ЛИСТ (Участки трасс из Revit)
                var wsSegments = workbook.Worksheets.Add("Участки трасс");
                BuildRouteSegmentsSheet(wsSegments, routeSegments, projectTitle);

                //var wsFullSegments = workbook.Worksheets.Add("КЖ_1.2");
                //BuildFullReport2Async (wsSegments, fullSegments, projectTitle);
                //await BuildFullReport2Async(fullSegments, projectTitle);
                byte[] fullSegmentsBytes = await _excelService.BuildFullReport2Async(fullSegments, projectMaterials, projectTitle, globalCableK);

                // 2. Загружаем эти байты во временную книгу ClosedXML
                using (var tempMs = new MemoryStream(fullSegmentsBytes))
                using (var tempWorkbook = new XLWorkbook(tempMs))
                {
                    // 3. копируем листы восновную книгу
                    foreach(var sourceSheet in tempWorkbook.Worksheets)
                    {
                        sourceSheet.CopyTo(workbook, sourceSheet.Name);                       
                    }
                }

                // 4. Оформление
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    string fileName = $"{objCode}.{discipline}_КЖ_{DateTime.Now:yyyyMMdd}.xlsx";
                    return File(content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileName);
                }
            }
        }

        /*
        private void BuildFullReport3(IXLWorksheet ws, List<VFullSegmentList> segments, string projTitle)
        {
            //Создание таблицы
            public enum ColumnKey
            {

            }

        }
        */

        private void BuildFullReport(IXLWorksheet ws, List<CableRoute> cables, string projTitle)
        {
            int currentRow = 4;
            // Закрепляем первые 3 строки (заголовки)
            ws.SheetView.FreezeRows(3);

            //Создаем заголовки
            var headerTag = ws.Range(1, 1, 3, 1);
            headerTag.Merge().Value = "Маркировка кабеля";

            var routeHeader = ws.Range(1, 2, 1, 3);
            routeHeader.Merge().Value = "Трасса";

            var startHeader = ws.Range(2, 2, 3, 2);
            startHeader.Merge().Value = "Начало";

            var endHeader = ws.Range(2, 3, 3, 3);
            endHeader.Merge().Value = "Конец";

            var cableHead = ws.Range(1, 4, 1, 9);
            cableHead.Merge().Value = "Кабель, провод";

            var projectHead = ws.Range(2, 4, 2, 6);
            projectHead.Merge().Value = "По проекту";

            var factHead = ws.Range(2, 7, 2, 9);
            factHead.Merge().Value = "Проложен";

            var markHead = ws.Cell(3, 4).Value = "Марка";
            var propertiesHead = ws.Cell(3, 5).Value = "Кол, число и сечение жил";
            var lengthHead = ws.Cell(3, 6).Value = "Длина, м";
            var factMarkHead = ws.Cell(3, 7).Value = "Марка";
            var factPropertiesHead = ws.Cell(3, 8).Value = "Кол, число и сечение жил";
            var factLengthHead = ws.Cell(3, 9).Value = "Длина, м";

            // --- 1. ИНФОРМАЦИЯ О ПРОЕКТЕ (справа сверху) ---
            // Строка 1: Проект
            var projRange = ws.Range(1, 10, 1, 13).Merge();
            projRange.Value = $"Проект: {projTitle}";
            projRange.Style.Font.SetBold().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);

            // Строка 2: Дата выгрузки
            var dateRange = ws.Range(2, 10, 2, 14).Merge();
            dateRange.Value = $"Дата выгрузки: {DateTime.Now:dd.MM.yyyy HH:mm}";
            dateRange.Style.Font.SetItalic().Font.SetFontSize(9).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);

            // --- 2. ЗАГОЛОВКИ УЧАСТКОВ (теперь только в 3-й строке) ---
            // Чтобы они были на одном уровне с "Марка", "Сечение" и т.д.
            ws.Cell(3, 10).Value = "№ уч.";
            ws.Cell(3, 11).Value = "Способ прокладки";
            ws.Cell(3, 12).Value = "Отметка";
            ws.Cell(3, 13).Value = "RevitId";
            ws.Cell(3, 14).Value = "№Участка в Revit";
            /*
            var indexHead = ws.Range(1, 10, 3, 10).Merge().Value = "Номер участка";
            var layingHead = ws.Range(1, 11, 3, 11).Merge().Value = "Способ прокладки";
            var levelHead = ws.Range(1, 12, 3, 12).Merge().Value = "Уровень/отметка";
            var revitIdHead = ws.Range(1, 13, 3, 13).Merge().Value = "RevitId";
            */
            ws.Range(1, 1, 3, 14).Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center) // По центру (горизонталь)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)     // По середине (вертикаль)
                    .Font.SetBold()              
                    .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            ws.Column(1).Width = 10;
            ws.Column(2).Width = 15;
            ws.Column(3).Width = 15;
            ws.Column(4).Width = 10;
            ws.Column(5).Width = 10;
            ws.Column(6).Width = 10;
            ws.Column(7).Width = 10;
            ws.Column(8).Width = 10;
            ws.Column(9).Width = 10;

            ws.Cell(3, 5).Style.Alignment.SetWrapText();
            ws.Cell(3, 8).Style.Alignment.SetWrapText();

            foreach (var cable in cables)
            {           

                // --- СТРОКА КАБЕЛЯ  ---
                var cableCell = ws.Cell(currentRow, 1);
                cableCell.Value = cable.CableTag;
                ws.Range(currentRow, 1, currentRow, 9).Style
                    .Font.SetBold()
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#D9EAD3")) // Светло-зеленый
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                ws.Cell(currentRow, 2).Value = cable.StartRoute;
                ws.Cell(currentRow, 3).Value = cable.EndRoute;
                ws.Cell(currentRow, 4).Value = cable.StartRoute;
                ws.Cell(currentRow, 6).Value = cable.CalculatedLength;
                currentRow++;

                // --- СПИСОК СЕГМЕНТОВ ---
                foreach (var seg in cable.Segments.OrderBy(s => s.IndexNumber))
                {
                    ws.Cell(currentRow, 1).Value = cable.CableTag;
                    ws.Cell(currentRow, 6).Value = seg.Length;
                    ws.Cell(currentRow, 10).Value = seg.IndexNumber;
                    ws.Cell(currentRow, 11).Value = seg.LayingMethod;
                    ws.Cell(currentRow, 12).Value = seg.SegmentLevel;
                    ws.Cell(currentRow, 13).Value = seg.RevitId;
                    ws.Cell(currentRow, 14).Value = seg.RevitSegmentTag;
                    currentRow++;
                }

                currentRow++; // Пустая строка для визуального разрыва
            }
            if (currentRow > 4)
            {
                var dataRange = ws.Range(4, 1, currentRow - 1, 14);
                //ws.Range(4, 1, currentRow - 1, 13).Style.Border.SetInsideBorder(XLBorderStyleValues.Thin);
                // 1. Внутренние линии (сетка)
                dataRange.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin);

                // 2. Внешние жирные (или обычные) границы всей таблицы
                dataRange.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                // 3. Выравнивание для всех данных сразу
                dataRange.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                dataRange.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
            }
            /*
            ws.Range(4, 1, currentRow, 9).Style
                    .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            */                   
            /*
            ws.Range(4, 1, currentRow, 9).Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center) // По центру (горизонталь)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center);    // По середине (вертикаль)
            */

        }

        private void BuildCablesOnly(IXLWorksheet ws, List<CableRoute> cables)
        {
            // Тут будет простая плоская таблица только из cable_list
            ws.Cell(1, 1).Value = "Марка кабеля";
            ws.Cell(1, 2).Value = "Длина";
            for (int i = 0; i < cables.Count; i++)
            {
                ws.Cell(i + 2, 1).Value = cables[i].CableTag;
                ws.Cell(i + 2, 2).Value = cables[i].CalculatedLength;
            }
        }

        private void BuildSegmentsOnly(IXLWorksheet ws, List<CableRoute> cables)
        {
            // Тут логика выгрузки чисто всех сегментов проекта в одну таблицу
        }


        private void BuildRouteSegmentsSheet(IXLWorksheet ws, List<RouteSegment> segments, string projTitle)
        {
            // Заголовок листа
            ws.Cell(1, 1).Value = $"Участки трасс. Проект: {projTitle}";
            ws.Range(1, 1, 1, 6).Merge().Style.Font.SetBold().Font.SetFontSize(14);

            // Шапка таблицы
            string[] headers = { "Id", "Индекс сегмента", "Длина, м", "Уровень/Отметка", "Способ прокладки", "Revit GUID" };
            for (int i = 0; i < headers.Length; i++)
            {
                var cell = ws.Cell(3, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.SetBold()
                          .Fill.SetBackgroundColor(XLColor.LightGray)
                          .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                          .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            }
            ws.Column(1).Width = 10;            
            ws.Column(2).Width = 10;
            ws.Column(3).Width = 10;
            ws.Column(4).Width = 15;
            ws.Column(5).Width = 20;
            ws.Column(6).Width = 50;

            // Заполнение данными
            int currentRow = 4;
            int counter = 1;

            foreach (var seg in segments)
            {
                ws.Cell(currentRow, 1).Value = seg.Id;                  
                ws.Cell(currentRow, 2).Value = seg.SegmentIndex;  
                ws.Cell(currentRow, 3).Value = seg.Length;
                ws.Cell(currentRow, 4).Value = seg.SegmentLevel;
                ws.Cell(currentRow, 5).Value = seg.LayingMethod;
                ws.Cell(currentRow, 6).Value = seg.RevitId;

                // Добавляем границы для строк данных
                ws.Range(currentRow, 1, currentRow, 6).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                currentRow++;
            }

            // Закрепляем шапку
            ws.SheetView.FreezeRows(3);
        }
    }
}
