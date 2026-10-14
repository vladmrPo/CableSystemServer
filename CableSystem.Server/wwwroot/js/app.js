// Блок вызова/фильтрации по объекту/проекту
const API_URL = "http://localhost:5170/api"; 
let currentProjectId = null; // Здесь храним ID выбранного проекта для всех функций
let currentProjectAvailableMaterials = [];


// 1. Тестовые данные (имитация того, что придет из БД Postgres через C# сервер)
/*
const cableData = [
    { id: 1, type: "cable", cableTag: "1-W1", startRoute: "ЩС-1", endRoute: "Датчик 1.1", cableType: "КПСнг-FRLS 1x2x0.75", globalK_reserve: 1.1 },
    { id: 101, type: "section", cableTag: "1-W1", revitSegmentTag: 1, layingMethod: "Труба ПВХ", length: 12.5 },
    { id: 102, type: "section", cableTag: "1-W1", revitSegmentTag: 2, layingMethod: "Гофра", length: 5.0 },
    
    { id: 2, type: "cable", cableTag: "1-W2", startRoute: "ЩС-1", endRoute: "Датчик 1.2", cableType: "КПСнг-FRLS 1x2x0.75", globalK_reserve: 1.15 },
    { id: 103, type: "section", cableTag: "1-W2", revitSegmentTag: 1, layingMethod: "Лоток", Length: 25.0 },
    { id: 104, type: "section", cableTag: "1-W2", revitSegmentTag: 2, layingMethod: "Труба ПВХ", Length: 3.2 }
];
*/

document.getElementById("globalCableK").addEventListener("input", () => {
    table.redraw(true); 
});

document.getElementById("staple-step").addEventListener("input", () => {
    table.redraw(true); 
});

document.getElementById("clamp-step").addEventListener("input", () => {
    table.redraw(true); 
});



// Функция сохранения 2026.05.05
async function saveData(cell, fieldName) {
    const row = cell.getRow();
    const data = row.getData();
    // ПРОВЕРКА: если поле пустое, подменяем его на 0 перед отправкой
    if (data.segmentReserveK === "" || data.segmentReserveK === null || isNaN(data.segmentReserveK)) {
        data.segmentReserveK = 0;
    }
   


    if (data.type === "cable") {
        try {
            const response = await fetch(`http://localhost:5170/api/cableManager/cables/${data.id}`, {
                method: "PUT",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(data)
            });

            if (response.ok) {
                if (response.status !== 204) { 
                    // Получаем актуальное состояние объекта из БД (то, что вернул контроллер через return Ok(cable))
                const updatedData = await response.json();
                
                // Обновляем данные в строке. Tabulator сравнит их и подправит только изменившиеся.
                // Если сервер не изменил Length, она вернется к старому значению автоматически.
                row.update(updatedData);
                }
                
                table.redraw(true); 
                
                console.log(`Кабель ${data.id} синхронизирован с БД`);
            } else {
                console.error("Сервер отклонил изменения");
            }
        } catch (err) {
            console.error("Ошибка при сохранении:", err);
            // Опционально: можно вызвать refreshData(), если всё совсем плохо
        }
    }

    if (data.type === "segment") {
        try {
            if(fieldName==="routeMaterialId"){

                if (data.idAvailableMaterialRoute === "" || isNaN(data.idAvailableMaterialRoute)) {
                    data.idAvailableMaterialRoute = null;
                    }

                data.routeMaterialId=data.idProjectMaterial;
                data.projectAvailableRouteMaterialId = data.idAvailableMaterialRoute;
            }

            if(fieldName==="fastenersRouteId"){

                if (data.idAvailableMaterialFastener === "" || isNaN(data.idAvailableMaterialFastener)) {
                    data.idAvailableMaterialFastener = null;
                    }

                data.fastenersRouteId=data.idProjectMaterial;
                data.projectAvailableFastenersRouteId = data.idAvailableMaterialFastener;
            }

            const response = await fetch(`http://localhost:5170/api/cableManager/segments/${data.id}`, {
                method: "PUT",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(data)
            });

            if (response.ok) {
                if (response.status !== 204) { 
                    // Получаем актуальное состояние объекта из БД (то, что вернул контроллер через return Ok(segment))
                const updatedData = await response.json();
                
                // Обновляем данные в строке. Tabulator сравнит их и подправит только изменившиеся.
                // Если сервер не изменил Length, она вернется к старому значению автоматически.
                row.update(updatedData);
                }
                
                
                // Перерисовываем таблицу для актуализации всех расчетов "Итого"
                table.redraw(true); 

                const cableRow = table.getRows().find(r => 
                    r.getData().type === "cable" && r.getData().cableTag === data.cableTag
                );

                if (cableRow) {
                    const newTotal = calculateTotal(data.cableTag);
                    // Обновляем кабель в таблице и запускаем его сохранение в БД
                    await cableRow.update({ calculatedLength: newTotal });
                    await syncCableLength(cableRow.getData());
                }
                
                console.log(`Участок ${data.id} синхронизирован с БД`);
            } else {
                console.error("Сервер отклонил изменения");
                await refreshData(); 
                alert("Ошибка сохранения: проверьте правильность ввода коэффициента.");
            }
        } catch (err) {
            console.error("Ошибка при сохранении:", err);
            // Опционально: можно вызвать refreshData(), если всё совсем плохо
        }
    }
}

//Функция сохранения материалов проекта
//saveProjectMaterials(data.id, selectedValue)
async function saveProjectMaterials(row, selectedValue, fieldName){
    console.log(`Зашли в async function saveProjectMaterials(element)`);
    try{

        const rowData = row.getData();

       if(!selectedValue){
            let idProjectMaterial = 0;

            if(fieldName==="cableMaterialId")
                idProjectMaterial = parseInt(rowData.idProjectMaterial);
           
            if(fieldName==="routeMaterialId")
                idProjectMaterial = parseInt(rowData.routeMaterialId); 

            if(fieldName==="fastenersRouteId")
                idProjectMaterial = parseInt(rowData.fastenersRouteId);  

            console.warn("Материал не выбран. Строку материала проекта удаляем из БД, начало алгоритма");

            const response = await fetch(`http://localhost:5170/api/projectMaterials/deleteSingle/${idProjectMaterial}`, {
            method: "DELETE",
            headers: {"Content-Type": "application/json"},
            //body: JSON.stringify(idProjectMaterial)
            });

            if(response.ok){
                //const result = await response.json();
                //if(result.idProjectMaterial)
                await row.update({
                    idProjectMaterial: null,
                    [fieldName]: null
                });
                console.log("Материал успешно удален из БД")
            } else{
                console.error("Сервер не смог удалить материал");
            }  
            return;     
        }            
       
        //const selectedMaterialId = rowElement.querySelector(".cable-select").value;
        //const totalLength = calculateTotal(rowData.cableTag);


        //!!!idProjectMaterial - нет в DTO при загрузке в таблицу: исправить БД, models, DTO и пр. !!!
        const projectMaterialDto= {            
            //id: 0,
            idProject: parseInt(rowData.idProject) || null,
            idMaterialsRegistry: parseInt(selectedValue),
            materialType: rowData.materialType,
            idProjectMaterial: parseInt(rowData.idProjectMaterial) || 0,
            //nameMaterial: null,
            //nameManufacturer: null,
            parameterMaterial: "{}",
            cableId: null,
            cableSegmentId: null,
            routeMaterialId: parseInt(rowData.routeMaterialId) || 0,
            fastenersRouteId: parseInt(rowData.fastenersRouteId) || 0,
            

        };
        console.log(`сформировали projectMaterialDto`);
        
        if(rowData.type==="cable"){            
            projectMaterialDto.cableId = parseInt(rowData.id) ;
            projectMaterialDto.idProject = null;
            //projectMaterialDto.cableSegmentId = null ;            
            projectMaterialDto.quantity = calculateTotal(rowData.cableTag);        
        }
 //ДОДЕЛАТЬ ФУНКЦИЮ, НАДО ПЕРЕДАВАТЬ В ПАРАМЕТР ВЫЗОВА ФУНКЦИИ НАЗВАНИЕ ИЗМЕНЯЕМОЙ ЯЧЕЙКИ И ВНУТРИ ИФА УЖЕ ТУТ ДЕЛАТЬ НЕСКОЛЬКО УСЛОВИЙ
        if(rowData.type==="segment"){  
            console.log(`Зашли в if(rowData.type==="segment")`);                 
            //projectMaterialDto.cableId = parseInt(rowData.cableId) || 0;
            projectMaterialDto.cableSegmentId = parseInt(rowData.id) ;  
            projectMaterialDto.idProject = null;       
            
            if(fieldName==="routeMaterialId")
            {
                projectMaterialDto.idProjectMaterial = projectMaterialDto.routeMaterialId;
                projectMaterialDto.quantity = calculateSegmentMaterialLength(rowData.id);
               
            }
            if(fieldName==="fastenersRouteId")
            {
                projectMaterialDto.idProjectMaterial = projectMaterialDto.fastenersRouteId;        
                projectMaterialDto.quantity = calculateFastener(rowData.id);
                //projectMaterialDto.projectAvailableFastenerRouteId = projectMaterialDto.idProjectMaterial;
            }
        }

        const response = await fetch("http://localhost:5170/api/projectMaterials/saveSingle", {
            method: "POST",
            headers: {"Content-Type": "application/json"},
            body: JSON.stringify(projectMaterialDto)
        });

        if(response.ok){
            const result = await response.json();
            if(result.idProjectMaterial)
                await row.update({idProjectMaterial: result.idProjectMaterial});
            console.log("Материал успешно занесен в БД")
        } else{
            console.error("Сервер не смог сохраниь материал");
        }        
    } catch (err){
        console.error("Ошибка сети при сохранении материала:", err);
    }
}

async function updateProjectMaterials(){
    try{
            
        const allMaterialsDtos = [];
        const allRows = table.getRows();

        for(const row of allRows){
            const rowData = row.getData();

            const projectMaterialDto = {            
                routeMaterialId: parseInt(rowData.routeMaterialId) || 0,
                fastenersRouteId: parseInt(rowData.fastenersRouteId) || 0,
            }

            if(rowData.type==="cable"){ 
                const idProjectMaterial = parseInt(rowData.idProjectMaterial) || 0;

                if(idProjectMaterial > 0)
                {
                    projectMaterialDto.cableId = parseInt(rowData.id) ;
                    projectMaterialDto.idProjectMaterial = idProjectMaterial;                  
                    projectMaterialDto.quantity = calculateTotal(rowData.cableTag);
                    allMaterialsDtos.push(projectMaterialDto);
                }                       
                continue; 
                
            }
    
            if(rowData.type==="segment"){  
                console.log(`Зашли в if(rowData.type==="segment")`);  
                /*
                console.log(`=== Отладка сегмента ID: ${rowData.id} ===`);
                console.log("Сырые данные строки (rowData):", rowData);
                console.log("Распарсенный routeMaterialId:", projectMaterialDto.routeMaterialId);
                console.log("Распарсенный fastenersRouteId:", projectMaterialDto.fastenersRouteId); 
                */
                projectMaterialDto.cableSegmentId = parseInt(rowData.id) ;      
                
                if(projectMaterialDto.routeMaterialId > 0)
                {
                    const tempRouteMaterialDto = {
                        idProjectMaterial: projectMaterialDto.routeMaterialId,
                        quantity: calculateSegmentMaterialLength(rowData.id)
                    }
                    allMaterialsDtos.push(tempRouteMaterialDto);               
                }
                if(projectMaterialDto.fastenersRouteId > 0)
                {
                    const tempFastenerRoute = {
                        idProjectMaterial: projectMaterialDto.fastenersRouteId,
                        quantity: calculateFastener(rowData.id)
                    }
                    allMaterialsDtos.push(tempFastenerRoute); 
                }
            }
        }
        const response = await fetch("http://localhost:5170/api/projectMaterials/saveBatch", {
            method: "POST",
            headers: {"Content-Type": "application/json"},
            body: JSON.stringify(allMaterialsDtos)
        });    
    
        if(response.ok){
            const result = await response.json();            
            console.log("Материалы успешно обновлены в БД")
        } else{
            console.error("Сервер не смог обновить материалы");
        }        
    } catch (err){
        console.error("Ошибка сети при обновлении материалов:", err);
    }
}

async function updateSegmentsMaterial(projectId, segmentRowsData, projAvailableMaterialId, fieldName){
    try{
        const segmentsDtos = [];
        //const allRows = table.getRows();
        //const cableSegmentRows = segmentRowsData.getRows();

        for(const rowData of segmentRowsData){
            //const rowData = row.getData();
           // const projectMaterialDto = rowData;
            const dto = { ...rowData };

            switch (fieldName){
                case "routeMaterialId":
                    dto.projectAvailableRouteMaterialId = projAvailableMaterialId;
                    dto.routeMaterialId = parseInt(rowData.routeMaterialId) || 0;
                    break;

                case "fastenersMaterialId":
                    dto.projectAvailableFastenersRouteId = projAvailableMaterialId;
                    dto.fastenersRouteId = parseInt(rowData.fastenersRouteId) || 0;
                    break;
                default:
                    break;
            }
            segmentsDtos.push(dto);
        }

        console.log("Отправляем DTO сегментов на сервер:", segmentsDtos);

        const response = await fetch(`http://localhost:5170/api/cableManager/segments/saveBatch?projectId=${projectId}`, {
            method: "POST",
            headers: {"Content-Type": "application/json"},
            body: JSON.stringify(segmentsDtos)
        });    
    
        if(response.ok){
            const result = await response.json();  
            await refreshData(projectId);          
            console.log("Сегменты успешно обновлены в БД")
            if (currentEditingCableData) {
                const allRowsData = table.getData();
                const refreshedSegments = allRowsData.filter(item => item.type === "segment" && item.cableTag === currentEditingCableData.cableTag);
                segmentsTable.setData(refreshedSegments);
            }
            
            alert("Материалы успешно применены ко всем участкам трассы.");
        } else{
            console.error("Сервер не смог обновить сегменнты");
            alert("Ошибка сервера при пакетном сохранении.");
        }     
    }catch (err){
        console.error("Ошибка сети при обновлении сегментов:", err);
        alert("Не удалось связаться с сервером.");
    }
}

function calculateTotal(cableTag) {
    const rows = table.getData();
    
    // 1. Глобальный уровень (из шапки HTML)
    const globalCableK = parseFloat(document.getElementById("globalCableK").value) || 1.0;
    
    // 2. Уровень кабеля: ищем строку кабеля в данных таблицы
    const cableRow = rows.find(item => item.type === "cable" && item.cableTag === cableTag);
    
    // Определяем "базовый" коэффициент для этого кабеля (индивидуальный или глобальный)
    let baseCableK = globalCableK;
    if (cableRow && cableRow.cableReserveK > 0) {
        baseCableK = parseFloat(cableRow.cableReserveK);
    }

    let totalSum = 0;

    // 3. Уровень сегмента: перебираем все участки
    rows.forEach(item => {
        if (item.type === "segment" && item.cableTag === cableTag) {
            const len = parseFloat(item.length) || 0;
            
            // ЛОГИКА: если у сегмента своя галочка — берем его К, иначе берем К кабеля (который уже может быть глобальным)
            //const finalK = item.useIndividualSegmentK ? (parseFloat(item.segmentK) || 1.0) : baseCableK;
            const segmentK = parseFloat(item.segmentReserveK);
            const finalK = (segmentK > 0) ? segmentK : baseCableK;

            totalSum += len * finalK;
        }
    });

    return totalSum.toFixed(2);
}

//!!!!!!! ДОДЕЛАТЬ ФУНК-Л ПОДСЧЕТА ДЛИНЫ МЕТАЛКИ С УЧЕТОТ КОЭФИЦИЕНТОВ (ПОСЛЕДНИЙ КУСОК: item => ...)
function calculateSegmentMaterialLength(segmentId){
    const rows = table.getData();
    // 1. Глобальный уровень (из шапки HTML)
    const globalCableK = parseFloat(document.getElementById("globalCableK").value) || 1.0;
    
    // 2. ищем строку сегмента в данных таблицы
    const segmentRow = rows.find(item => item.type === "segment" && item.id === segmentId);

    //3 поиск кабеля, к котором относится данный сегмент
    const cableRow = rows.find(item => item.type === "cable" && item.cableTag === segmentRow.cableTag);
    
    // Определяем "базовый" коэффициент для сегмента (кабеля или глобальный)
    let baseCableK = globalCableK;
    if (cableRow && cableRow.cableReserveK > 0) {
        baseCableK = parseFloat(cableRow.cableReserveK);
    }

    let lengthSegmentMaterial = 0;
        
    const len = parseFloat(segmentRow.length) || 0;        
    
    const segmentK = parseFloat(segmentRow.segmentReserveK);
    const finalK = (segmentK > 0) ? segmentK : baseCableK;
    
    lengthSegmentMaterial = len * finalK;
    
    return lengthSegmentMaterial.toFixed(2);
} 

function calculateFastener(segmentId){
    const stapleStep = parseFloat(document.getElementById("staple-step").value) || 0.3;
    const lengthSegment = calculateSegmentMaterialLength(segmentId);    
    let quantityFastener = Math.ceil(lengthSegment/stapleStep);
    return quantityFastener;
}

//Инициализация таблицы

// Переменная для хранения текущего редактируемого кабеля (чтобы правая панель знала контекст)
let currentEditingCableData = null;

// Переменная для экземпляра правой таблицы сегментов (инициализируем её ниже)
let segmentsTable = null;

// 3. Инициализация таблицы Tabulator (Левая панель — Кабельный журнал)
var table = new Tabulator("#cables-table", {
    layout: "fitColumns",
    selectable: true,
    placeholder: "Выберите объект и проект",
    
        // Мы оставляем здесь только те колонки, которые относятся к кабелю
    columns: [
        {title: "Id", field: "id", width: 60, hozAlign: "center"},
        {title: "Маркировка кабеля", field: "cableTag", width: 100, hozAlign: "center"},
        {title: "Начало", field: "startRoute", width: 120, hozAlign: "left"},
        {title: "Конец", field: "endRoute", width: 120, hozAlign: "left"},
        
        // ВЕРНУЛИ КОЛОНКУ: Выбор марки кабеля (как была в rowFormatter)
        {title: "Кабель", field: "idAvailableMaterial", width: 350, headerSort: false,
            formatter: function(cell) {
                const data = cell.getData();
                if (data.type !== "cable") return "";

                const select = document.createElement("select");
                select.className = "cable-select";
                select.style.cssText = "width: 100%; padding: 2px; border: 1px solid #ccc; border-radius: 4px; font-family: inherit;";
                select.innerHTML = loadProjectAvailableMaterialsByType(data.idAvailableMaterial, "cable");

                select.addEventListener('change', async function(e) {
                    const selectedValue = e.target.value;
                    const materialId = selectedValue ? parseInt(selectedValue) : null;
                    const row = cell.getRow();

                    // Обновляем ID материала в объекте строки Tabulator
                    await row.update({ idAvailableMaterial: materialId }); 
                    
                    const selectedOption = select.options[select.selectedIndex];
                    const tempRegistryId = selectedOption.getAttribute("data-registry");
                    const registryId = tempRegistryId ? parseInt(tempRegistryId) : null;

                    await saveProjectMaterials(row, registryId, "cableMaterialId");
                    saveData(cell);
                    
                    table.redraw(true);
                });

                return select;
            }
        },

        // ВЕРНУЛИ КОЛОНКУ: Коэффициент запаса кабеля
        {title: "К.запас", field: "cableReserveK", width: 80, hozAlign: "center", 
            editor: "number", editorParams: {step: 0.01},
            cellEdited: async function(cell) {
                const row = cell.getRow();
                const data = row.getData();
                const val = parseFloat(cell.getValue()) || 0;
                
                const total = calculateTotal(data.cableTag);
                
                await row.update({ 
                    cableReserveK: val, 
                    calculatedLength: total 
                });

                const payload = {
                    ...row.getData(),
                    cableReserveK: val,
                    calculatedLength: total
                };

                await syncCableLength(payload);
                updateProjectMaterials();
                table.redraw(true); 
            }
        },
        
        // Колонка отображения Итоговой длины кабеля
        {title: "Длина, м", field: "calculatedLength", width: 100, hozAlign: "center",
            formatter: function(cell) {
                const data = cell.getData();
                if (data.type === "cable") {
                    const total = calculateTotal(data.cableTag);
                    return `<span style='color: #28a745; font-weight: bold;'>${total}</span>`;
                }
                return "";
            }
        },

        // КНОПКА: Управление шторкой редактирования участков
        {
            title: "Участки", 
            width: 90, 
            hozAlign: "center", 
            headerSort: false,
            formatter: function() {
                return "<button class='edit-cable-btn' style='padding: 3px 8px; background: #007bff; color: white; border: none; border-radius: 4px; cursor: pointer;'>⚙ Участки</button>";
            },
            cellClick: function(e, cell) {
                e.stopPropagation();
                const cableData = cell.getData();
                if (cableData.type === "cable") {
                    openCableEditPanel(cableData);
                }
            }
        },

        // колонка удаления кабеля
        {
            title: "Удалить", 
            width: 50, 
            hozAlign: "center", 
            headerSort: false,
            formatter: function() {
                return "<button style='padding: 2px 6px; background: #dc3545; color: white; border: none; border-radius: 4px; cursor: pointer;'>✕</button>";
            },
            cellClick: async function(e, cell) {
                e.stopPropagation();
                const data = cell.getData();
                if (data.type !== "cable") return;
                
                if (!confirm(`Удалить кабель ${data.cableTag} и все его участки?`)) return;
                
                try {
                    const response = await fetch(`http://localhost:5170/api/cableRoute/cable/${data.id}`, { method: 'DELETE' });
                    if (response.ok) {
                        if (currentEditingCableData && currentEditingCableData.id === data.id) {
                            closeCableEditPanel();
                        }
                        refreshData(currentProjectId);
                    } else {
                        alert("Ошибка при удалении кабеля");
                    }
                } catch (err) {
                    console.error("Ошибка:", err);
                }
            }
        }
    ],
     // Модифицированный rowFormatter: теперь он просто красит кабели и скрывает строки-сегменты,
    // чтобы они не мешались в главном журнале (ведь они теперь будут жить справа!)
    rowFormatter: function(row) {
        const data = row.getData();
        const el = row.getElement();

        if (data.type === "segment") {
            // Прячем сегменты из левой таблицы, так как они переезжают в правую панель
            el.style.display = "none";
            return;
        }

        if (data.type === "cable") {
            el.style.backgroundColor = "#e9ecef";
            el.style.fontWeight = "bold";
            el.style.borderTop = "2px solid #dee2e6";
            el.style.borderBottom = "1px solid #ccc";
            el.style.display = ""; // Показываем кабель
        }
    }
});


    function openCableEditPanel(cableData) {
        currentEditingCableData = cableData;

        const leftPanel = document.getElementById("left-panel");
        const rightPanel = document.getElementById("right-panel");

        // Плавно сжимаем левую панель до 35%
        leftPanel.style.setProperty("width", "20%", "important");
        leftPanel.style.setProperty("max-width", "20%", "important");
        leftPanel.style.setProperty("flex", "0 0 20%", "important");

        // Плавно разворачиваем правую панель на 65%
        rightPanel.style.setProperty("display", "flex", "important");
        rightPanel.style.setProperty("flex-direction", "column", "important");
        rightPanel.style.setProperty("width", "80%", "important");
        rightPanel.style.setProperty("max-width", "80%", "important");
        rightPanel.style.setProperty("flex", "0 0 80%", "important");
        rightPanel.style.setProperty("background", "#f8f9fa", "important");
        rightPanel.style.setProperty("border", "1px solid #dee2e6", "important");
        rightPanel.style.setProperty("border-radius", "4px", "important");
        rightPanel.style.setProperty("padding", "15px", "important");
        rightPanel.style.setProperty("box-sizing", "border-box", "important");

        // Скрываем колонки в левом журнале
        
        table.hideColumn("startRoute");
        table.hideColumn("endRoute");
        table.hideColumn("idAvailableMaterial");
        table.hideColumn("cableReserveK"); 
       

        const labelBlock = document.getElementById("selected-cable-label");

        labelBlock.innerHTML = `
        <span style="font-size: 1.1em; font-weight: bold; margin-right: 15px;">Трасса: <span style="color: #000000;">${cableData.cableTag}</span></span>
        
        <span style="font-size: 0.9em; margin-right: 10px;">КНС для всех:</span>
        <select id="bulk-conduit-select" style="padding: 3px; border: 1px solid #0008f9; border-radius: 4px; margin-right: 20px; max-width: 220px;">
            ${loadProjectAvailableMaterialsByType(null, "conduit")}
        </select>
        
        <span style="font-size: 0.9em; margin-right: 10px;">Крепеж для всех:</span>
        <select id="bulk-fastener-select" style="padding: 3px; border: 1px solid #0008f9; border-radius: 4px; max-width: 220px;">
            ${loadProjectAvailableMaterialsByType(null, ["fastener_kit", "fastener_single"])}
        </select>
        `;

        // Чтобы элементы не прижимались к краям и шли ровно, самому контейнеру заголовка 
        // (если у него еще нет этих стилей в CSS) можно разово включить флекс-режим:
        labelBlock.style.display = "flex";
        labelBlock.style.alignItems = "center";
        labelBlock.style.flexWrap = "nowrap";

            // =============================================================================
            // ОБРАБОТЧИКИ ГРУППОВЫХ СЕЛЕКТОВ В ШТОРКЕ
            // =============================================================================

        const bulkConduit = document.getElementById("bulk-conduit-select");
        const bulkFastener = document.getElementById("bulk-fastener-select");

        // 1. Слушатель для массового выбора Кабеленесущей системы (КНС)
        bulkConduit.addEventListener("change", async (e) => {
            const selectValue = e.target.value;
            if (!selectValue) return; // Если выбрали обратно пустую строку "-- Не выбран --", ничего не делаем

            const projectAvailableRouteMaterialId = parseInt(selectValue); // ID доступного материала проекта (projectAvailable...Id)
            
            const segmentRowsData = segmentsTable.getData(); 

            if (segmentRowsData.length === 0) {
                console.warn("В правой панели нет сегментов для обновления.");
                bulkConduit.value = "";
                return;
            }

            console.log(`Запуск группового обновления КНС для ${segmentRowsData.length} сегментов.`);

            await updateSegmentsMaterial(currentProjectId, segmentRowsData, projectAvailableRouteMaterialId, "routeMaterialId");
            await updateProjectMaterials();
            
            console.log(`Групповой выбор КНС: projectAvailableRouteMaterialId=${projectAvailableRouteMaterialId}`);

            // После выполнения всей логики сбрасываем селект визуально в дефолт
            bulkConduit.value = "";
        });

        // 2. Слушатель для массового выбора Крепежа
        bulkFastener.addEventListener("change", async (e) => {
            const selectValue = e.target.value;
            if (!selectValue) return;

            const projectAvailableFastenersRouteId = parseInt(selectValue); // ID доступного материала проекта (projectAvailable...Id)
            
            const segmentRowsData = segmentsTable.getData(); 

            if (segmentRowsData.length === 0) {
                console.warn("В правой панели нет сегментов для обновления.");
                bulkConduit.value = "";
                return;
            }

            console.log(`Запуск группового обновления КНС для ${segmentRowsData.length} сегментов.`);

            await updateSegmentsMaterial(currentProjectId, segmentRowsData, projectAvailableFastenersRouteId, "fastenersMaterialId");
            await updateProjectMaterials();
            
            console.log(`Групповой выбор КНС: projectAvailableFastenersRouteId=${projectAvailableFastenersRouteId}`);

            // После выполнения всей логики сбрасываем селект визуально в дефолт
            bulkConduit.value = "";
        });
        
        // Фильтруем сегменты и грузим в правую таблицу
        const allRowsData = table.getData();
        const cableSegments = allRowsData.filter(item => item.type === "segment" && item.cableTag === cableData.cableTag);
        
        segmentsTable.setData(cableSegments);
    }

// Функция закрытия правой панели редактирования
function closeCableEditPanel() {
    currentEditingCableData = null;

    const leftPanel = document.getElementById("left-panel");
    const rightPanel = document.getElementById("right-panel");

    // Возвращаем левую панель на 100%
    leftPanel.style.setProperty("width", "100%", "important");
    leftPanel.style.setProperty("max-width", "100%", "important");
    leftPanel.style.setProperty("flex", "1 1 auto", "important");

    // Полностью гасим и скрываем правую панель
    rightPanel.style.setProperty("width", "0", "important");
    rightPanel.style.setProperty("max-width", "0", "important");
    rightPanel.style.setProperty("display", "none", "important");

    // Возвращаем столбцы в левый журнал
    
    table.showColumn("startRoute");
    table.showColumn("endRoute");
    table.showColumn("idAvailableMaterial");
    table.showColumn("cableReserveK");
      
    table.redraw(true);
}

    // Слушатель для кнопки закрытия шторки на HTML-странице
    document.getElementById("btn-close-edit-panel").addEventListener("click", closeCableEditPanel);

    

    // 3.1 Инициализация ПРАВОЙ таблицы (Исключительно для сегментов/участков)
    segmentsTable = new Tabulator("#segments-table", {
        layout: "fitColumns",
        height: "350px", // Фиксируем высоту, чтобы внутри шторки был аккуратный скролл
        placeholder: "У этого кабеля нет участков трассы",
        
        columns: [
            {
                title: "", 
                width: 40, 
                hozAlign: "center", 
                headerSort: false,
                formatter: function() {
                    return "<span style='color:red; cursor:pointer; font-weight:bold;'>✕</span>";
                },
                cellClick: async function(e, cell) {
                    const rowData = cell.getData();
                    if (!confirm("Удалить этот участок?")) return;

                    try {
                        const response = await fetch(`http://localhost:5170/api/cableRoute/segment/${rowData.id}`, { method: 'DELETE' });
                        if (response.ok) {
                            const tag = rowData.cableTag;
                            cell.getRow().delete(); // Удаляем из правой таблицы
                            
                            const leftSegmentRow = table.getRows().find(r=>r.getData().type ==="segment" && r.getData().id === rowData.id);
                            leftSegmentRow.delete(); 
                            // Мягко обновляем Итого в левой таблице кабелей
                            const leftRow = table.getRows().find(r => r.getData().type === "cable" && r.getData().cableTag === tag);
                            if (leftRow) {
                                const newTotal = calculateTotal(tag);
                                await leftRow.update({ calculatedLength: newTotal });
                                await syncCableLength(leftRow.getData());
                            }
// !!!!!!!!!!!!!!!!!!! синхронизировать данные сегментов из правой ТщвуАшдеукблю с левой, так как в  левой остаются старый сегмент до удаления
                            
                            //Для обновления отрисовки таблиц
                            //-------------------------------
                            // Чтобы не закрывать шторку, мы делаем хитрый фокус:
                            // 1. Загружаем свежие данные с сервера
                            if (!currentEditingCableData) return;
                            const cableData = currentEditingCableData; 
                            await refreshData(currentProjectId);

                            await updateProjectMaterials();
                            
                            // 2. Находим этот же кабель в обновленном списке
                            const updatedAllRows = table.getData();
                            const refreshedCableData = updatedAllRows.find(item => item.type === "cable" && item.id === cableData.id);
                            
                            // 3. Переоткрываем панель с новыми данными, чтобы инженер сразу увидел новый участок внизу списка!
                            if (refreshedCableData) {
                                openCableEditPanel(refreshedCableData);
                            }
                                    } else {
                                        alert("Ошибка при удалении участка");
                                    }
                                } catch (err) {
                                    console.error("Ошибка:", err);
                                }
                            }
                            //-------------------------------
            },
            {title: "Id", field: "id", width: 50, hozAlign: "center"},
            {title: "№", field: "revitSegmentTag", width: 60, hozAlign: "center"},
            {title: "Отметка", field: "segmentLevel", width: 90, hozAlign: "center", editor: "input",
                cellEdited: async function(cell) {
                    await saveData(cell);

                    const data = cell.getRow().getData();
                    const newValue = cell.getValue();

                    const leftSegmentRow = table.getRows().find(r => 
                    r.getData().type === "segment" && r.getData().id === data.id
                    );

                    if (leftSegmentRow) {
                    await leftSegmentRow.update({ segmentLevel: newValue });
                    }

                }
            },
            {title: "Длина, м", field: "length", width: 90, hozAlign: "center", editor: "number",
                editable: function(cell) {
                    return !cell.getRow().getData().revitId; 
                },
                cellEdited: async function(cell) {
                    await saveData(cell);     
                    

                    const data = cell.getRow().getData();
                    const newValue = cell.getValue();

                    const leftSegmentRow = table.getRows().find(r => 
                    r.getData().type === "segment" && r.getData().id === data.id
                    );

                    if (leftSegmentRow) {
                    await leftSegmentRow.update({ length: newValue });
                    }

                    const leftCableRow = table.getRows().find(r => r.getData().type === "cable" && r.getData().cableTag === data.cableTag);

                    if (leftCableRow) {
                    const newTotal = calculateTotal(data.cableTag);                    
                    await leftCableRow.update({ calculatedLength: newTotal });
                    await syncCableLength(leftCableRow.getData());
                    }  
                    
                    await updateProjectMaterials();
                }
            },
            {title: "Коэф.", field: "segmentReserveK", width: 70, hozAlign: "center", editor: "number", editorParams: {step: 0.1},
                cellEdited: async function(cell) {
                    await saveData(cell); 

                    const data = cell.getRow().getData();
                    const newValue = cell.getValue();

                    const leftSegmentRow = table.getRows().find(r => 
                    r.getData().type === "segment" && r.getData().id === data.id
                    );

                    if (leftSegmentRow) {
                    await leftSegmentRow.update(data);
                    }

                    await updateProjectMaterials();

                    const leftCableRow = table.getRows().find(r => r.getData().type === "cable" && r.getData().cableTag === data.cableTag);

                    if (leftCableRow) {
                    const newTotal = calculateTotal(data.cableTag);                    
                    await leftCableRow.update({ calculatedLength: newTotal });
                    await syncCableLength(leftCableRow.getData());
                    }     
                }
            },
            {title: "Способ прокладки", field: "layingMethod", width: 130, editor: "input",
                cellEdited: async function(cell) {
                    await saveData(cell);

                    const data = cell.getRow().getData();
                    const newValue = cell.getValue();

                    const leftSegmentRow = table.getRows().find(r => 
                    r.getData().type === "segment" && r.getData().id === data.id
                    );

                    if (leftSegmentRow) {
                    await leftSegmentRow.update({ layingMethod: newValue });
                    }                    
                }
            },
            {title: "Кабеленесущая система", field: "idAvailableMaterialRoute", width: 250, headerSort: false,
                formatter: function(cell){
                    const data = cell.getData();
                    const select = document.createElement("select");
                    select.className = "conduit-select";
                    select.style.cssText = "width: 100%; padding: 2px; border: 1px solid #ccc; border-radius: 4px; font-family: inherit;";
                    select.innerHTML = loadProjectAvailableMaterialsByType(data.projectAvailableRouteMaterialId, "conduit");

                    select.addEventListener('change', async function() {
                        const selectValue = select.value;
                        const materialId = selectValue ? parseInt(selectValue) : null;
                        const row = cell.getRow(); 

                        await row.update({ projectAvailableRouteMaterialId: materialId }); 
                        
                        cell.setValue(selectValue, false);
                        
                        const selectedOption = select.options[select.selectedIndex];
                        const tempRegistryId = selectedOption.getAttribute("data-registry");
                        const registryId = tempRegistryId ? parseInt(tempRegistryId) : null;
                        
                        await saveProjectMaterials(row, registryId, "routeMaterialId");
                        await saveData(cell, "routeMaterialId"); 
                        
                        const leftSegmentRow = table.getRows().find(r => 
                        r.getData().type === "segment" && r.getData().id === row.getData().id
                        );

                        if (leftSegmentRow) {
                            await leftSegmentRow.update(row.getData());
                        }
                        

                    });
                    return select;
                }
            },  
            {title: "Крепеж", field: "idAvailableMaterialFastener", width: 700, headerSort: false,
                formatter: function(cell){
                    const data = cell.getData();
                    const select = document.createElement("select");
                    select.className = "fastener-select";
                    select.style.cssText = "width: 100%; padding: 2px; border: 1px solid #ccc; border-radius: 4px; font-family: inherit;";
                    select.innerHTML = loadProjectAvailableMaterialsByType(data.projectAvailableFastenersRouteId, ["fastener_kit", "fastener_single"]);
        
                    select.addEventListener('change', async function() {
                        const selectValue = select.value;
                        const materialId = selectValue ? parseInt(selectValue) : null;
                        const row = cell.getRow(); 

                        await row.update({ projectAvailableFastenersRouteId: materialId });
                        cell.setValue(selectValue, false);

                        const selectedOption = select.options[select.selectedIndex];
                        const tempRegistryId = selectedOption.getAttribute("data-registry");
                        const registryId = tempRegistryId ? parseInt(tempRegistryId) : null;

                        await saveProjectMaterials(row, registryId, "fastenersRouteId");
                        await saveData(cell, "fastenersRouteId");

                         const leftSegmentRow = table.getRows().find(r => 
                        r.getData().type === "segment" && r.getData().id === row.getData().id
                        );

                        if (leftSegmentRow) {
                            await leftSegmentRow.update(row.getData());
                        }
                    });
                    return select;
                }
            }
        ]
    });


        // Слушатель для кнопки "+ Добавить участок трассы" внутри правой панели
    document.getElementById("btn-add-segment-right").addEventListener("click", async () => {
        // Если ни один кабель не выбран для редактирования — ничего не делаем
        if (!currentEditingCableData) return;

        // Ссылаемся на данные кабеля, который сейчас открыт в шторке
        const cableData = currentEditingCableData; 
        
        // Создаем новый "пустой" сегмент (Твоя оригинальная структура)
        const newSegment = {
            idCableRoute: cableData.id,
            length: 1.0,           // Стандартная длина
            segmentReserveK: 0,    // По умолчанию берет К кабеля
            segmentLevel: "",      // Начальный уровень
            revitSegmentTag: null  // Пометка, что создано вручную
        };

        // Формируем пакет для сервера
        const payload = {
            idProject: parseInt(currentProjectId),
            cableTag: cableData.cableTag,
            id: cableData.id,
            segments: [newSegment] 
        }; 
        
        console.log("Отправляем из шторки на добавление участка:", payload);                    

        try {
            const response = await fetch(`http://localhost:5170/api/cableRoute/single`, {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(payload)
            });

            if (response.ok) {
                console.log("Новый участок успешно добавлен в БД");
                
                // Чтобы не закрывать шторку, мы делаем хитрый фокус:
                // 1. Загружаем свежие данные с сервера
                await refreshData(currentProjectId);
                
                // 2. Находим этот же кабель в обновленном списке
                const updatedAllRows = table.getData();
                const refreshedCableData = updatedAllRows.find(item => item.type === "cable" && item.id === cableData.id);

                const leftCableRow = table.getRows().find(r => r.getData().type === "cable" && r.getData().cableTag === cableData.cableTag);

                if (leftCableRow) {
                    const newTotal = calculateTotal(leftCableRow.getData().cableTag);
                    // Обновляем кабель в таблице и запускаем его сохранение в БД
                    await leftCableRow.update({ calculatedLength: newTotal });
                    await syncCableLength(leftCableRow.getData());
                }
 
                 await updateProjectMaterials();

                // 3. Переоткрываем панель с новыми данными, чтобы инженер сразу увидел новый участок внизу списка!
                if (refreshedCableData) {
                    openCableEditPanel(refreshedCableData);
                }
            } else {
                const err = await response.text();
                console.error("Ошибка сервера при добавлении участка:", err);
                alert("Ошибка при добавлении: " + err);
            }
        } catch (err) {
            console.error("Ошибка сети при добавлении участка:", err);
        }
    });

    // ВТОРОЙ БЛОК СОЗДАНИЯ ТАБЛИЦЫ КОНЕЦ


async function syncCableLength(cableData) {
    try {
        console.log(`Синхронизация итоговой длины для ${cableData.cableTag}...`);
        
        const response = await fetch(`http://localhost:5170/api/cableManager/cables/${cableData.id}`, {
            method: "PUT",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(cableData) // Отправляем весь объект кабеля
        });

        if (!response.ok) {
            console.error("Не удалось синхронизировать длину кабеля");
        }
    } catch (err) {
        console.error("Ошибка при синхронизации кабеля:", err);
    }
}

// 4. Функция для загрузки данных с сервера (когда C# BacglobalKend будет готов)
async function refreshData(projectId) {
    if (!projectId) return;
    try {
        currentProjectId = projectId; // Обновляем глобальный ID
        // 1. Загружаем настройки (не ждем кабелей)
        await loadProjectSettings(projectId);

        const response = await fetch(`http://localhost:5170/api/cableManager/journal/${projectId}`);
        if (response.ok) {
            const data = await response.json();
            table.setData(data);
        }
    } catch (err) {
        console.warn("Локальный сервер C# не отвечает.");
    }
}

// ЛОГИКА РАБОТЫ С НАСТРОЙКАМИ
async function loadProjectSettings(projectId) {
    try{       
        const res = await fetch(`http://localhost:5170/api/cableManager/projects/${projectId}/settings`);
        
        if (!res.ok) throw new Error(`Ошибка сервера: ${res.status}`);

        const settings = await res.json();

        // Перебираем пришедшие ключи и ищем инпуты с такими же ID в HTML
        for (const [key, value] of Object.entries(settings)) {
            const input = document.getElementById(key);
            if (input) input.value = value;
        }
        table.redraw(true); // Пересчитываем итоги, когда коэффициенты подтянулись
    }catch(err) {
        console.error("Не удалось подгрузить настройки:", err);
    }
}

document.querySelectorAll('.column input').forEach(input => {
    input.addEventListener('change', async (e) => {
        const payload = { KeyParameter: e.target.id, ValueParameter: e.target.value };

            console.log("Отправляем настройки:", payload); // Для самопроверки
        try{
            const response = await fetch(`http://localhost:5170/api/cableManager/projects/${currentProjectId}/settings`, {
            method: "PUT",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(payload)
            });
            if (!response.ok) {
                const errorData = await response.json();
                console.error("Ошибка сервера:", errorData)
            }
        }
        catch(err) {
            console.error("Ошибка сети:", err);
            
        }
        

                // 3. ОБНОВЛЯЕМ ВСЕ КАБЕЛИ В БД
        const cableRows = table.getRows().filter(r => r.getData().type === "cable");

        for (const cRow of cableRows) {
            const cData = cRow.getData();
            const newTotal = calculateTotal(cData.cableTag);

            // Обновляем данные в памяти таблицы
            await cRow.update({ calculatedLength: newTotal });

            // Отправляем обновленный кабель в БД через "тихую" функцию
            await syncCableLength(cRow.getData());
        }
        
        console.log("Все кабели пересчитаны и сохранены в БД с учетом глобального К");

        await updateProjectMaterials();   
        table.redraw(true); 

    })
        
});


// Пример: загружаем данные для проекта №1 при открытии страницы
window.addEventListener('DOMContentLoaded', async () => {   
    refreshData();
});

//Слушатель кнопки Экспорта в эксель
document.addEventListener("DOMContentLoaded", () => {
    const exportExcelBtn = document.getElementById("btn-export-excel")
    if(exportExcelBtn)
    {
        exportExcelBtn.onclick = async () => {
            if (!currentProjectId) {
                alert("Сначала выберите объект и проект!");
                return;
            }

            try {
                const response = await fetch(`http://localhost:5170/api/export/excel/byProject?projectId=${currentProjectId}`);
                
                if (!response.ok) {
                    throw new Error(`Ошибка сервера: ${response.status}`);
                }

                // 3. Важно: скачиваем полученный файл
                const blob = await response.blob();
                const url = window.URL.createObjectURL(blob);
                const a = document.createElement('a');
                a.href = url;
                
                // Имя файла при скачивании
                a.download = `Проект_${currentProjectId}_экспорт.xlsx`; 
                document.body.appendChild(a);
                a.click();
                a.remove();
                window.URL.revokeObjectURL(url);
                
            } catch (error) {
                console.error("Ошибка при экспорте:", error);
                alert("Не удалось скачать файл. Попробуйте позже.");
            }    
        }
    }
});

document.addEventListener("DOMContentLoaded", () => {
    const objectSelect = document.getElementById("object-select");
    const projectSelect = document.getElementById("project-select");

     // --- БЛОК МОДАЛЬНОГО ОКНА ---
    const modal = document.getElementById("cable-modal");
    const openBtn = document.getElementById("open-modal-btn");
    const closeBtn = document.getElementById("close-modal-btn");
    const saveCableBtn = document.getElementById("save-new-cable-btn");

    if (openBtn) {
        openBtn.onclick = () => {
            if (!currentProjectId) {
                alert("Сначала выберите объект и проект!");
                return;
            }
            modal.style.display = "block";
        };
    }

    if (closeBtn) {
        closeBtn.onclick = () => { modal.style.display = "none"; };
    }

    // Закрытие при клике на темный фон
    window.onclick = (event) => {
        if (event.target == modal) modal.style.display = "none";
    };

    //БЛОК кнопка сохранения начало
    if (saveCableBtn) {
        saveCableBtn.onclick = async () => {
            // 1. Собираем данные из полей модального окна
            const cableTag = document.getElementById("modal-cable-tag").value;
            const cableType = document.getElementById("modal-cable-type").value;
            const startRoute = document.getElementById("modal-cable-start").value;
            const endRoute = document.getElementById("modal-cable-end").value;

            // Валидация: не даем создать кабель без маркировки
            if (!cableTag) {
                alert("Введите маркировку кабеля!");
                return;
            }

            // 2. Формируем объект по структуре вашего контроллера (CableRoute)
            const newCable = {
                idProject: parseInt(currentProjectId), // Привязка к проекту
                cableTag: cableTag,
                cableType: cableType,
                startRoute: startRoute,
                endRoute: endRoute,
                segments: [] // Создаем без сегментов, как и договаривались
            };

            try {
                // 3. Отправляем POST-запрос на ваш контроллер
                const response = await fetch(`http://localhost:5170/api/cableRoute/single`, {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify(newCable)
                });

                if (response.ok) {
                    console.log("Кабель успешно создан");
                    
                    // 4. Закрываем окно и очищаем поля
                    modal.style.display = "none";
                    document.getElementById("modal-cable-tag").value = "";
                    document.getElementById("modal-cable-type").value = "";
                    
                    // 5. Обновляем таблицу, чтобы увидеть новый кабель
                    refreshData(currentProjectId); 
                } else {
                    const errorText = await response.text();
                    alert("Ошибка при сохранении: " + errorText);
                }
            } catch (err) {
                console.error("Ошибка сети:", err);
                alert("Не удалось связаться с сервером.");
            }
        };
    }
    //Блок сохранения конец

    //Блок удаления начало
    // Функция удаления одного кабеля
        async function deleteCable(id) {
            if (!confirm("Удалить этот кабель и все его участки?")) return;

            try {
                const response = await fetch(`/api/cableRoute/cable/${id}`, { method: 'DELETE' });
                if (response.ok) {
                    // Удаляем строку из таблицы без перезагрузки страницы
                    table.deleteRow(id); 
                    console.log("Кабель удален");
                } else {
                    alert("Ошибка при удалении кабеля");
                }
            } catch (err) {
                console.error("Ошибка запроса:", err);
            }
        }
        
        document.getElementById("clear-project-btn")?.addEventListener("click", async () => {
            // Проверяем, выбран ли проект в данный момент
            if (!currentProjectId) {
                alert("Сначала выберите проект в списке!");
                return;
            }

            const confirmDelete = confirm("ВНИМАНИЕ! Это действие безвозвратно удалит ВСЕ кабели и участки текущего проекта. Вы уверены?");
            
            if (confirmDelete) {
                try {
                    const response = await fetch(`http://localhost:5170/api/cableRoute/project/${currentProjectId}/clear`, {
                        method: 'DELETE'
                    });

                    if (response.ok) {
                        console.log("Журнал проекта очищен");
                        // Обновляем данные в таблице (она станет пустой)
                        refreshData(currentProjectId); 
                        alert("Журнал проекта успешно удален.");
                    } else {
                        const errorText = await response.text();
                        alert("Ошибка при очистке: " + errorText);
                    }
                } catch (err) {
                    console.error("Ошибка запроса:", err);
                    alert("Не удалось связаться с сервером.");
                }
            }
        });
            
            //Блок удаления конец


    // ----------------------------

    // 1. Загружаем объекты при открытии страницы
    loadObjects();

    // 2. Слушаем выбор объекта
    objectSelect.addEventListener("change", (e) => {
        const objectId = e.target.value;
        
        // Очищаем и блокируем список проектов, если объект не выбран
        projectSelect.innerHTML = '<option value="">Выберите проект...</option>';
        projectSelect.disabled = true;

        if (objectId) {
            loadProjects(objectId);
        }
    });
    
    // 3. Слушаем выбор проекта (для будущей загрузки таблицы Tabulator)
    projectSelect.addEventListener("change", async (e) => {
        const projectId = e.target.value;
        if (projectId) {
            console.log("Выбран проект ID:", projectId);
            // Здесь будет вызов функции обновления Tabulator: 
            // updateTable(projectId);
            // 1. Сохраняем ID в глобальную переменную (чтобы настройки знали куда сохраняться)
            currentProjectId = projectId; 
            
            // 2. ВЫЗЫВАЕМ функцию загрузки данных (она у вас описана ниже в коде)
            await loadProjectAvailableMaterials();
            refreshData(projectId); 
        }
    });
});

// Функция получения объектов
async function loadObjects() {
    try {
        const response = await fetch(`${API_URL}/objects`);
        if (!response.ok) throw new Error("Ошибка загрузки объектов");
        
        const objects = await response.json();
        const select = document.getElementById("object-select");

        objects.forEach(obj => {
            const option = document.createElement("option");
            option.value = obj.id; // Проверьте регистр (id или Id в JSON)
            option.textContent = obj.nameObject; // Соответствует вашему C# полю
            select.appendChild(option);
        });
    } catch (error) {
        console.error("Ошибка:", error);
        alert("Не удалось загрузить список объектов");
    }
}

// Функция получения проектов по ID объекта
async function loadProjects(objectId) {
    try {
        const response = await fetch(`${API_URL}/projects?objectId=${objectId}`);
        if (!response.ok) throw new Error("Ошибка загрузки проектов");
        
        const projects = await response.json();
        const select = document.getElementById("project-select");

        if (projects.length > 0) {
            projects.forEach(proj => {
                const option = document.createElement("option");
                option.value = proj.id;
                option.textContent = proj.nameProject;
                select.appendChild(option);
            });
            select.disabled = false; // Разблокируем список
        }
    } catch (error) {
        console.error("Ошибка:", error);
    }
}

//БЛОК СОЗДАНИЯ ОБЪЕКТОВ И ПРОЕКТА НАЧАЛО

//ОКНО СОЗДАНИЯ ОТКРЫТИЕ И ЗАКРЫТИЕ
document.addEventListener("DOMContentLoaded", () => {
    const hModal = document.getElementById("hierarchy-modal");
    const btnOpen = document.getElementById("btn-open-hierarchy");
    const btnClose = document.getElementById("btn-close-hierarchy");

    if (btnOpen && hModal) {
        btnOpen.onclick = () => {
            console.log("Кнопка нажата!"); // Проверка в консоли (F12)
            hModal.style.display = "block";
            
            // Синхронизация списка объектов
            const mainSelect = document.getElementById("object-select");
            const modalSelect = document.getElementById("modal-object-select");
            if (mainSelect && modalSelect) {
                modalSelect.innerHTML = mainSelect.innerHTML;
                if(modalSelect.options.length > 0 && modalSelect.options[0].value === "") {
                    modalSelect.remove(0);
                }
            }
        };
    }

    if (btnClose) {
        btnClose.onclick = () => {
            hModal.style.display = "none";
        };
    }
});

// Сохранение ОБЪЕКТА
document.getElementById("btn-save-object").onclick = async () => {
    const payload = {
        NameObject: document.getElementById("input-obj-name").value,
        CodeObject: document.getElementById("input-obj-code").value,
        YearObject: parseInt(document.getElementById("input-obj-year").value)
    };

    if (!payload.NameObject || !payload.CodeObject) return alert("Заполните название и код объекта");

    const response = await fetch('http://localhost:5170/api/objects', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    });

    if (response.ok) {
        alert("Объект создан!");
        location.reload();
    } else {
        const err = await response.text();
        alert("Ошибка: " + err);
    }
};

// Сохранение ПРОЕКТА
document.getElementById("btn-save-project").onclick = async () => {
    const payload = {
        IdWorkObject: parseInt(document.getElementById("modal-object-select").value),
        Discipline: document.getElementById("input-proj-discipline").value,
        NameProject: document.getElementById("input-proj-name").value
    };

    if (!payload.IdWorkObject || !payload.Discipline) return alert("Выберите объект и укажите марку (Discipline)");

    const response = await fetch('http://localhost:5170/api/projects', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    });

    if (response.ok) {
        alert("Проект успешно добавлен!");
        location.reload();
    } else {
        const err = await response.text();
        alert("Ошибка сервера: " + err);
    }
};
//БЛОК СОЗДАНИЯ ОБЪЕКТОВ И ПРОЕКТА КОНЕЦ

//БЛОК НАЧАЛО создания слушателя открытия СПРАВОЧНИКА МАТЕРИАЛОВ в новой/этой же вкладки 
document.addEventListener("DOMContentLoaded", () => {
    const btnOpen = document.getElementById("btn-open-registry-materials");
    
    if (btnOpen) {
        btnOpen.onclick = () => {
            console.log("Открытие справочника материалов. Кнопка нажата!"); // Проверка в консоли (F12)
                        
           const url = currentProjectId
            ? `materialsRegistry.html?projectId=${encodeURIComponent(currentProjectId)}`
            : "materialsRegistry.html";

    window.location.href = url;
        };
    }
    /*
    if (btnClose) {
        btnClose.onclick = () => {
            hModal.style.display = "none";
        };
    }
    */
});
//БЛОК КОНЕЦ создания слушателя открытия СПРАВОЧНИКА МАТЕРИАЛОВ в новой/этой же вкладки 


//Загрузка материалов конкретного проекта из БД 
    async function loadProjectAvailableMaterials(){
        try{
            const response = await fetch(`/api/ProjectAvailableMaterials/project/${currentProjectId}`);
            // Обязательно проверяем, что сервер ответил успешно (код 200)
            if(!response.ok){
                throw new Error(`Ошибка cервера: ${response.status}`)
            }
            // Парсим прилетевший JSON (список твоих ProjectAvailableMaterialDto)
            const projectAvailableMaterials = await response.json();
            // Загружаем живые данные в левую таблицу
            currentProjectAvailableMaterials = projectAvailableMaterials;
            //projectTable.setData(projectAvailableMaterials);
            // Передаем эти же живые данные в фильтры, чтобы они наполнились уникальными значениями!
            //fillFiltersOptions(projectAvailableMaterials);
        } catch(error){
            console.error("Не удалось загрузить материалы проекта:", error);
            // Меняем заглушку в таблице, чтобы пользователь понял, что сеть упала
           // globalTable.setPlaceholder("Ошибка при загрузке данных. Попробуйте позже.");
        }
    }

    //Загрузка допустимых кабелей для выбора его в строке кабеля
    function loadProjectAvailableMaterialsByType(idCurrentAvailableMaterial, type){
        const availableMaterials = currentProjectAvailableMaterials.filter(m => type.includes(m.materialType));
        //const availableMaterials = currentProjectAvailableMaterials.filter(m => m.materialType === type);
        //console.log(idCurrentAvailableMaterial);
        //console.log(type);
        //console.log(availableMaterials);
        const isNoneSelected = (!idCurrentAvailableMaterial) ? "selected" : "";
        //console.log(isNoneSelected);
        let optionsHtml = `<option value="" ${isNoneSelected}>-- Не выбран --</option>`;

        optionsHtml+=availableMaterials.map( m =>{
            const isSelected = (m.id == idCurrentAvailableMaterial) ? "selected" : "";
            //console.log(m.id);
            //console.log(idCurrentAvailableMaterial);
            //console.log(isSelected);
            return `<option value="${m.id}" data-registry="${m.idMaterialsRegistry}" ${isSelected}>${m.nameMaterial}</option>`;
        }).join('');   
        
        return optionsHtml;

    }

