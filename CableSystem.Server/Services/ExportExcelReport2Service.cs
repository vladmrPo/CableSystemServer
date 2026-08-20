using CableSystem.Server.Models;
using ClosedXML.Excel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Services
{
    public enum ColumnKey
    {
        Id,
        IdCableRoute,
        RevitSegmentTag,
        SegmentLevel,
        SegmentReserveK,
        Length,
        ConduitName,
        RouteQuantity,
        FastenerName,
        FastenerQuantity,
        IdProject,
        CableTag,
        StartRoute,
        EndRoute,
        CableType,
        CableProperties,
        CalculatedLength,
        CableName,
        CableQuantity,
        FactCableType,
        FactCableProperties,
        FactCableQuantity,
        CableReserveK,
        NameMaterial,
        Sku,
        Manufacturer,
        Abbreviation,
        TotalQuantity,
        Position,
        TypeDoc,
        SingleWeight,
        Comment
    }


    public class ExcelColumnConfig
    {
        public ColumnKey Key { get; set; }
        public string[] HeaderLevels { get; set; } // Ровно 3 элемента для 3-х строк шапки
        public double Width { get; set; }
        public bool WrapText { get; set; }
    }

    public class ExportExcelReport2Service : IExportExcelReport2Service
    {
        private static readonly List<ExcelColumnConfig> _columnsConfigProjMaterials = new()
        {
            new() { Key = ColumnKey.Position, Width = 7, HeaderLevels = ["Позиция", "1"] },
            new() { Key = ColumnKey.NameMaterial, Width = 60, HeaderLevels = ["Наименование и технические характеристики", "2"] },
            new() { Key = ColumnKey.TypeDoc, Width = 15, HeaderLevels = ["Тип, марка, обозначение документа, опросного листа", "3"] },
            new() { Key = ColumnKey.Sku, Width = 15, HeaderLevels = ["Код оборудования, изделия, материала", "4"] },
            new() { Key = ColumnKey.Manufacturer, Width = 20, HeaderLevels = ["Завод-изготовитель", "5"] },
            new() { Key = ColumnKey.Abbreviation, Width = 10, WrapText = true, HeaderLevels = ["Еденица измерения", "6"] },
            new() { Key = ColumnKey.TotalQuantity, Width = 10, HeaderLevels = ["Количество", "7"] },
            new() { Key = ColumnKey.SingleWeight, Width = 10, HeaderLevels = ["Масса еденицы, кг", "8"] },
            new() { Key = ColumnKey.Comment, Width = 25, HeaderLevels = ["Примечание", "9"] },

            new() { Key = ColumnKey.IdProject, Width = 10, HeaderLevels = ["id проекта", "id проекта"] }
        };

        private static readonly List<ExcelColumnConfig> _columnsConfig = new()
        {
            new() { Key = ColumnKey.CableTag, Width = 10, HeaderLevels = ["Маркировка кабеля", "Маркировка кабеля", "Маркировка кабеля"] },
            new() { Key = ColumnKey.StartRoute, Width = 15, HeaderLevels = ["Трасса", "Начало", "Начало"] },
            new() { Key = ColumnKey.EndRoute, Width = 15, HeaderLevels = ["Трасса", "Конец", "Конец"] },
    
            // Группа "По проекту"
            new() { Key = ColumnKey.CableType, Width = 20, HeaderLevels = ["Кабель, провод", "По проекту", "Марка"] },
            new() { Key = ColumnKey.CableProperties, Width = 15, WrapText = true, HeaderLevels = ["Кабель, провод", "По проекту", "Кол, число и сечение жил"] },
            new() { Key = ColumnKey.CableQuantity, Width = 10, HeaderLevels = ["Кабель, провод", "По проекту", "Длина, м"] },
    
            // Группа "Проложен"
            new() {Key = ColumnKey.FactCableType, Width = 20, HeaderLevels = ["Кабель, провод", "Проложен", "Марка"] },
            new() {Key = ColumnKey.FactCableProperties, Width = 15, WrapText = true, HeaderLevels = ["Кабель, провод", "Проложен", "Кол, число и сечение жил"] },
            new() {Key = ColumnKey.FactCableQuantity, Width = 10, HeaderLevels = ["Кабель, провод", "Проложен", "Длина, м"] },
    
            // Специфика сегментов
            new() { Key = ColumnKey.RevitSegmentTag, Width = 10, HeaderLevels = ["№ уч.Revit", "№ уч.Revit", "№ уч.Revit"] },
            new() { Key = ColumnKey.SegmentLevel, Width = 12, HeaderLevels = ["Отметка", "Отметка", "Отметка"] },
            new() { Key = ColumnKey.SegmentReserveK, Width = 12, HeaderLevels = ["Коэф. запаса", "Коэф. запаса", "Коэф. запаса"] },
            new() { Key = ColumnKey.Length, Width = 10, HeaderLevels = ["Длина участка", "Длина участка", "Длина участка"] },
            new() { Key = ColumnKey.ConduitName, Width = 30, HeaderLevels = ["Кабеленесущая система", "Кабеленесущая система", "Кабеленесущая система"] },
            new() { Key = ColumnKey.RouteQuantity, Width = 10, HeaderLevels = ["Кол-во", "Кол-во", "Кол-во"] },
            new() { Key = ColumnKey.FastenerName, Width = 50, HeaderLevels = ["Крепеж", "Крепеж", "Крепеж"] },
            new() { Key = ColumnKey.FastenerQuantity, Width = 15, HeaderLevels = ["Кол-во", "Кол-во", "Кол-во"] }
        };

        private static readonly List<ExcelColumnConfig> _columnsConfigCabJur = _columnsConfig
            .Where(c => c.Key == ColumnKey.CableTag ||
                        c.Key == ColumnKey.StartRoute ||
                        c.Key == ColumnKey.EndRoute ||
                        c.Key == ColumnKey.CableType ||
                        c.Key == ColumnKey.CableProperties ||
                        c.Key == ColumnKey.CableQuantity ||
                        c.Key == ColumnKey.FactCableType ||
                        c.Key == ColumnKey.FactCableProperties ||
                        c.Key == ColumnKey.FactCableQuantity ||
                        c.Key == ColumnKey.SegmentReserveK)
            .ToList();

        public Task<byte[]> BuildFullReport2Async(List<VFullSegmentList> segments, List<VProjectMaterialsSummary> materials, string projTitle, double globalCableK)
        {
            // Создаем книгу Excel и лист прямо здесь, внутри сервиса
            using var workbook = new XLWorkbook();
            var ws1 = workbook.Worksheets.Add("Отчет по сегментам");
            var ws2 = workbook.Worksheets.Add("КЖ");
            var ws3 = workbook.Worksheets.Add("Материалы");

            // Шаг А: Вызываем отрисовку шапки и передаем туда наш лист
            GenerateSmartHeader(ws1, _columnsConfig, projTitle, globalCableK, "full_segment_list");

            // Шаг Б: Вызываем метод заполнения данных и передаем туда этот же лист
            BuildFullReport2(ws1, segments, _columnsConfig, projTitle, "full_segment_list");

            GenerateSmartHeader(ws2, _columnsConfigCabJur, projTitle, globalCableK, "cable_list");

            BuildFullReport2(ws2, segments, _columnsConfigCabJur, projTitle, "cable_list");

            GenerateSmartHeader(ws3, _columnsConfigProjMaterials, projTitle, globalCableK, "project_materials_summary");

            BuilProjMaterialsReport(ws3, materials, _columnsConfigProjMaterials, projTitle);

            // Шаг В: Упаковываем всё в массив байт
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            return Task.FromResult(stream.ToArray());
        }

        private void GenerateSmartHeader(IXLWorksheet ws, List<ExcelColumnConfig> columns, string projTitle, double globalCableK, string typeExport)
        {
            int totalCols = columns.Count;

            switch (typeExport)
            {
                case "full_segment_list":
                case "cable_list":

                    // Шаг 1. Просто заполняем все ячейки текстом и применяем базовые свойства колонок
                    for (int colIdx = 0; colIdx < totalCols; colIdx++)
                    {
                        var config = columns[colIdx];
                        int excelCol = colIdx + 1; // В Excel индексация с 1

                        // Устанавливаем ширину колонки
                        ws.Column(excelCol).Width = config.Width;

                        // Заполняем 3 строки текста для этой колонки
                        for (int rowIdx = 0; rowIdx < 3; rowIdx++)
                        {
                            var cell = ws.Cell(rowIdx + 1, excelCol);
                            cell.Value = config.HeaderLevels[rowIdx];

                            if (config.WrapText)
                            {
                                cell.Style.Alignment.SetWrapText();
                            }
                        }
                    }

                    // Шаг 2. Динамический горизонтальный Merge для групп на основе Ключей (ColumnKey)
                    //Группа "Трасса"
                    int routeStart = GetCol(columns, ColumnKey.StartRoute);
                    int routeEnd = GetCol(columns, ColumnKey.EndRoute);
                    // Группа "По проекту" (Строка 1 и Строка 2)
                    int projStart = GetCol(columns, ColumnKey.CableType);
                    int projEnd = GetCol(columns, ColumnKey.CableQuantity);
                    // Группа "Проложен" (Строка 1 и Строка 2)
                    int factStart = GetCol(columns, ColumnKey.FactCableType);
                    int factEnd = GetCol(columns, ColumnKey.FactCableQuantity);


                    ws.Range(1, routeStart, 1, routeEnd).Merge();
                    ws.Range(2, routeStart, 3, routeStart).Merge();
                    ws.Range(2, routeEnd, 3, routeEnd).Merge();
                    ws.Range(1, projStart, 1, factEnd).Merge(); // Объединяем "Кабель, провод"
                    ws.Range(2, projStart, 2, projEnd).Merge(); // Объединяем "По проекту"
                    ws.Range(2, factStart, 2, factEnd).Merge(); // Объединяем "Проложен"


                    // Шаг 3. Автоматический вертикальный Merge для всех ОСТАЛЬНЫХ колонок
                    // Проходим по каждой колонке: если текст на всех 3-х уровнях одинаковый, схлопываем её вертикально
                    for (int colIdx = 0; colIdx < totalCols; colIdx++)
                    {
                        var config = _columnsConfig[colIdx];
                        int excelCol = colIdx + 1;

                        // Если это НЕ колонки из групп "По проекту" и "Проложен" — делаем полный вертикальный мерж
                        if (config.Key != ColumnKey.CableType && config.Key != ColumnKey.CableProperties && config.Key != ColumnKey.CableQuantity &&
                            config.Key != ColumnKey.FactCableType && config.Key != ColumnKey.FactCableProperties && config.Key != ColumnKey.FactCableQuantity &&
                            config.Key != ColumnKey.StartRoute && config.Key != ColumnKey.EndRoute)
                        {
                            ws.Range(1, excelCol, 3, excelCol).Merge();
                        }
                    }


                    // Шаг 4. Добавляем инфо о проекте справа сверху (начиная со следующей колонки после таблицы)
                    int infoStartCol = totalCols + 1;

                    var projRange = ws.Range(1, infoStartCol, 1, infoStartCol + 3).Merge();
                    projRange.Value = $"Проект: {projTitle}";
                    projRange.Style.Font.SetBold().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);

                    var dateRange = ws.Range(2, infoStartCol, 2, infoStartCol + 4).Merge();
                    dateRange.Value = $"Дата выгрузки: {DateTime.Now:dd.MM.yyyy HH:mm}";
                    dateRange.Style.Font.SetItalic().Font.SetFontSize(9).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);


                    var projReserveK = ws.Range(3, infoStartCol, 3, infoStartCol + 3).Merge();
                    projReserveK.Value = $"Общий коэф.запаса: {globalCableK}";
                    projReserveK.Style.Font.SetBold().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);


                    // Шаг 5. Применяем общие стили ко всей шапке (сетка, шрифты, выравнивание)
                    // Ограничиваем область стилей: строки 1-3, колонки от 1 до totalCols
                    var headerStylesRange = ws.Range(1, 1, 3, totalCols);
                    headerStylesRange.Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Font.SetBold()
                        .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);


                    ws.SheetView.FreezeRows(3);

                    break;


                case "project_materials_summary":

                    for (int colIdx = 0; colIdx < totalCols; colIdx++)
                    {
                        var config = columns[colIdx];
                        int excelCol = colIdx + 1; // В Excel индексация с 1

                        // Устанавливаем ширину колонки
                        ws.Column(excelCol).Width = config.Width;

                        // Заполняем 3 строки текста для этой колонки
                        for (int rowIdx = 0; rowIdx < 2; rowIdx++)
                        {
                            var cell = ws.Cell(rowIdx + 1, excelCol);
                            cell.Value = config.HeaderLevels[rowIdx];

                            if (config.WrapText)
                            {
                                cell.Style.Alignment.SetWrapText();
                            }
                        }
                    }

                    // Добавляем инфо о проекте справа сверху (начиная со следующей колонки после таблицы)
                    infoStartCol = totalCols + 1;

                    projRange = ws.Range(1, infoStartCol, 1, infoStartCol + 3).Merge();
                    projRange.Value = $"Проект: {projTitle}";
                    projRange.Style.Font.SetBold().Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);

                    dateRange = ws.Range(2, infoStartCol, 2, infoStartCol + 4).Merge();
                    dateRange.Value = $"Дата выгрузки: {DateTime.Now:dd.MM.yyyy HH:mm}";
                    dateRange.Style.Font.SetItalic().Font.SetFontSize(9).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);

                    // Применяем общие стили ко всей шапке (сетка, шрифты, выравнивание)
                    headerStylesRange = ws.Range(1, 1, 2, totalCols);
                    headerStylesRange.Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Font.SetBold()
                        .Border.SetInsideBorder(XLBorderStyleValues.Thin)
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);


                    ws.SheetView.FreezeRows(3);

                    break;

            }
        }


        private int GetCol(List<ExcelColumnConfig> columns, ColumnKey key)
        {
            // Находим позицию в списке конфигурации и прибавляем 1 (так как в Excel всё с единицы)
            int index = columns.FindIndex(c => c.Key == key);
            if (index == -1)
                throw new Exception($"Колонка {key} не найдена в конфигурации!");

            return index + 1;
        }


        private void BuildFullReport2(IXLWorksheet ws, List<VFullSegmentList> segments, List<ExcelColumnConfig> columns, string projTitle, string typeExport)
        {
            switch (typeExport)
            {
                case "full_segment_list":
                case "cable_list":

                    int firstCol = GetCol(columns, ColumnKey.CableTag);
                    int greenZoneEnd = GetCol(columns, ColumnKey.FactCableQuantity);
                    int totalTableWidth = columns.Count;
                    int currentRow = 4;
                    int lastIndexSegment = 0;

                    var lastSegment = segments[lastIndexSegment];

                    foreach (var segment in segments)
                    {
                            // --- СТРОКА КАБЕЛЯ ---
                        if (segment.CableTag != lastSegment.CableTag || currentRow == 4)
                        {
                            //if (currentRow > 4)
                            //    currentRow++;

                            ws.Cell(currentRow, GetCol(columns, ColumnKey.CableTag)).Value = segment.CableTag;
                            ws.Cell(currentRow, GetCol(columns, ColumnKey.StartRoute)).Value = segment.StartRoute;
                            ws.Cell(currentRow, GetCol(columns, ColumnKey.EndRoute)).Value = segment.EndRoute;
                            ws.Cell(currentRow, GetCol(columns, ColumnKey.CableType)).Value = segment.CableType;
                            ws.Cell(currentRow, GetCol(columns, ColumnKey.CableProperties)).Value = segment.CableProperties;
                            ws.Cell(currentRow, GetCol(columns, ColumnKey.CableQuantity)).Value = segment.CableQuantity;
                            ws.Cell(currentRow, GetCol(columns, ColumnKey.SegmentReserveK)).Value = segment.CableReserveK;
                            // Стили для строки кабеля (динамические границы и цвет)
                            ws.Range(currentRow, firstCol, currentRow, greenZoneEnd).Style
                                .Font.SetBold()
                                .Fill.SetBackgroundColor(XLColor.FromHtml("#D9EAD3"))
                                .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                            lastSegment = segment;
                            currentRow++;
                        }

                        if (typeExport == "full_segment_list")
                        {
                            // --- СПИСОК СЕГМЕНТОВ ---
                            ws.Cell(currentRow, GetCol(columns, ColumnKey.CableTag)).Value = segment.CableTag;
                            ws.Cell(currentRow, GetCol(columns, ColumnKey.CableQuantity)).Value = segment.Length;
                            ws.Cell(currentRow, GetCol(columns, ColumnKey.RevitSegmentTag)).Value = segment.RevitSegmentTag;
                            ws.Cell(currentRow, GetCol(columns, ColumnKey.SegmentLevel)).Value = segment.SegmentLevel;
                            ws.Cell(currentRow, GetCol(columns, ColumnKey.SegmentReserveK)).Value = segment.SegmentReserveK;
                            ws.Cell(currentRow, GetCol(columns, ColumnKey.Length)).Value = segment.Length;
                            ws.Cell(currentRow, GetCol(columns, ColumnKey.ConduitName)).Value = segment.ConduitName;
                            ws.Cell(currentRow, GetCol(columns, ColumnKey.RouteQuantity)).Value = segment.RouteQuantity;
                            ws.Cell(currentRow, GetCol(columns, ColumnKey.FastenerName)).Value = segment.FastenerName;
                            ws.Cell(currentRow, GetCol(columns, ColumnKey.FastenerQuantity)).Value = segment.FastenerQuantity;

                            currentRow++;
                        }                        
                    }

                    // Финальная сетка для данных тоже станет динамической по ширине:
                    if (currentRow > 4)
                    {
                        var dataRange = ws.Range(4, 1, currentRow - 1, totalTableWidth);
                        dataRange.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin);
                        dataRange.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                        dataRange.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        dataRange.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                    }


                    break;


                default:
                    break;
            }


        }


        private void BuilProjMaterialsReport(IXLWorksheet ws, List<VProjectMaterialsSummary> materials, List<ExcelColumnConfig> columns, string projTitle)
        {
            int currentRow = 3;
            int totalTableWidth = columns.Count;

            foreach (var material in materials)
            {
                ws.Cell(currentRow, GetCol(columns, ColumnKey.NameMaterial)).Value = material.NameMaterial;
                ws.Cell(currentRow, GetCol(columns, ColumnKey.Sku)).Value = material.Sku;
                ws.Cell(currentRow, GetCol(columns, ColumnKey.Manufacturer)).Value = material.Manufacturer;
                ws.Cell(currentRow, GetCol(columns, ColumnKey.Abbreviation)).Value = material.Abbreviation;
                ws.Cell(currentRow, GetCol(columns, ColumnKey.TotalQuantity)).Value = material.TotalQuantity;

                currentRow++;
            }

            if (currentRow > 3)
            {
                var dataRange = ws.Range(3, 1, currentRow - 1, totalTableWidth);
                dataRange.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin);
                dataRange.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                dataRange.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                dataRange.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
            }
        }
    }
}
