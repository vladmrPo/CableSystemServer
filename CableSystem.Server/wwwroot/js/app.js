/**
 * Конфигурация данных и таблицы для Revit Cable Manager
 */

// 1. Тестовые данные (имитация того, что придет из БД Postgres через C# сервер)
/*
const cableData = [
    { id: 1, type: "cable", cableTag: "1-W1", startRoute: "ЩС-1", endRoute: "Датчик 1.1", cableType: "КПСнг-FRLS 1x2x0.75", k_reserve: 1.1 },
    { id: 101, type: "section", cableTag: "1-W1", revitSegmentTag: 1, layingMethod: "Труба ПВХ", length: 12.5 },
    { id: 102, type: "section", cableTag: "1-W1", revitSegmentTag: 2, layingMethod: "Гофра", length: 5.0 },
    
    { id: 2, type: "cable", cableTag: "1-W2", startRoute: "ЩС-1", endRoute: "Датчик 1.2", cableType: "КПСнг-FRLS 1x2x0.75", k_reserve: 1.15 },
    { id: 103, type: "section", cableTag: "1-W2", revitSegmentTag: 1, layingMethod: "Лоток", Length: 25.0 },
    { id: 104, type: "section", cableTag: "1-W2", revitSegmentTag: 2, layingMethod: "Труба ПВХ", Length: 3.2 }
];
*/


// 2. Вспомогательная функция для расчета итоговой длины кабеля
/*
function calculateTotal(cableId) {
    const rows = table.getData();
    let sum = 0;
    let k = 1.0;

    // Ищем коэффициент кабеля и суммируем его участки
    rows.forEach(item => {
        if (item.type === "cable" && item.id === cableId) {
            k = parseFloat(item.k_reserve) || 1.0;
        }
        if (item.type === "section" && item.parent_id === cableId) {
            sum += parseFloat(item.length) || 0;
        }
    });

    return (sum * k).toFixed(2);
}
*/

// Функция сохранения (добавьте её в app.js)
async function saveData(cell) {
    const data = cell.getRow().getData();
    if (data.type === "section") {
        await fetch(`/api/cableTable/segment/${data.id}`, {
            method: "PUT",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(data)
        });
    }
}

function calculateTotal(cableTag) {
    const rows = table.getData();
    let sum = 0;
    let k = 1.0;

    rows.forEach(item => {
        // Ищем строку кабеля по CableTag, чтобы взять коэффициент
        if (item.type === "cable" && item.cableTag === cableTag) {
            k = parseFloat(item.k_reserve) || 1.0;
        }
        // Ищем участки, у которых такой же CableTag
        if (item.type === "section" && item.cableTag === cableTag) {
            sum += parseFloat(item.length) || 0;
        }
    });

    return (sum * k).toFixed(2);
}

// 3. Инициализация таблицы Tabulator
var table = new Tabulator("#cables-table", {
    //data: cableData, // Загружаем данные
    layout: "fitColumns",
    selectable: true,
    
    // Определение колонок для обычных строк (участков)
    columns: [
        {title: "Id", field: "id", width: 60, hozAlign: "center"},
        {title: "Маркировка кабеля", field: "cableTag", width: 100, hozAlign: "center"},
        {title: "Номер участка, м", field: "revitSegmentTag", width: 100, hozAlign: "center"},
        {title: "Уровень/отметка", field: "segmentLevel", width: 100, hozAlign: "center"},
        {title: "Длина участка, м", field: "length", width: 100, hozAlign: "center", editor: "number",
            cellEdited: function(cell) {
                // При изменении длины участка — перерисовываем всю таблицу для обновления "Итого"
                table.redraw(true); 
                saveData(cell);     // для сохранения в БД
            }
        },
        {title: "Способ прокладки", field: "layingMethod", width: 150, hozAlign: "right", editor: "input"},
        {title: "Кабеленесущая система", field: "layingMethod", width: 200, hozAlign: "right", editor: "input"},
        {title: "Крепеж", field: "layingMethod", width: 200, hozAlign: "right", editor: "input"},

    ],

    // Форматирование строк (главная магия здесь)
    rowFormatter: function(row) {
        var data = row.getData();

        if (data.type === "cable") {
            const el = row.getElement();
            
            // Стилизация строки кабеля (серая плашка)
            el.style.backgroundColor = "#e9ecef";
            el.style.fontWeight = "bold";
            el.style.borderTop = "2px solid #dee2e6";
            el.style.borderBottom = "1px solid #ccc";

            // Вычисляем текущее "Итого"
            const CalculatedLength = calculateTotal(data.cableTag);

            // Создаем кастомный HTML-интерфейс внутри строки
            var container = document.createElement("div");
            container.style.display = "flex";
            container.style.alignItems = "center";
            container.style.padding = "10px 15px";
            container.style.gap = "15px";

            container.innerHTML = `
                <div style="color: #007bff; min-width: 90px; font-size: 1.1em;">🔌 ${data.cableTag}</div>
                <div>Начало: <input type="text" class="c-start" value="${data.startRoute}" style="width:80px; padding:2px;"></div>
                <div>Конец: <input type="text" class="c-end" value="${data.endRoute}" style="width:80px; padding:2px;"></div>
                <div>Кабель: <select style="width:180px; padding:2px;"><option>${data.cableType}</option></select></div>
                
                <div style="margin-left: auto; display: flex; align-items: center; gap: 10px;">
                    <span>К.запас:</span>
                    <input type="number" step="0.01" class="k-input" value="${data.k_reserve}" style="width:55px; padding:2px;">
                    <div style="background: #fff; padding: 4px 10px; border-radius: 4px; border: 1px solid #adb5bd; min-width: 100px;">
                        Итого: <span style="color: #28a745;">${CalculatedLength}</span> м
                    </div>
                </div>
            `;

            // Очищаем стандартные ячейки и вставляем наш контейнер
            el.innerHTML = "";
            el.appendChild(container);

            // Слушатель изменения коэффициента запаса
            const kInput = container.querySelector('.k-input');
            kInput.addEventListener('change', (e) => {
                const newK = parseFloat(e.target.value);
                // Обновляем данные в объекте строки
                row.update({k_reserve: newK});
                // Перерисовываем, чтобы обновилось "Итого"
                table.redraw(true);
                
                console.log(`Обновлен К.запаса для ${data.cableTag}: ${newK}`);
                // Тут в будущем будет fetch() к твоему C# API
            });
        }
    },
});

// 4. Функция для загрузки данных с сервера (когда C# Backend будет готов)
async function refreshData() {
    try {
        const response = await fetch('http://localhost:5000/api/cableTable');
        if (response.ok) {
            const data = await response.json();
            table.setData(data);
        }
    } catch (err) {
        console.warn("Локальный сервер C# не отвечает. Используются демо-данные.");
    }
}

// Пример: загружаем данные для проекта №1 при открытии страницы
window.addEventListener('DOMContentLoaded', () => {
    fetch('/api/cableTable/table/1')
        .then(res => res.json())
        .then(data => table.setData(data))
        .catch(err => console.error("БД недоступна:", err));
});

