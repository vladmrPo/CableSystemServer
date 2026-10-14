document.addEventListener("DOMContentLoaded", () => {
    // 1. ТЕСТОВЫЕ ДАННЫЕ (Имитация БД)
    const fakeGlobalMaterials = [
        { idRegistry: 1, materialType: "Кабель", nameManufacturer: "Камкабель", nameMaterial: "Кабель ВВГнг-LS 3х2.5", unit: "м", parametersMaterial: '{"outerDiameter": 10.2, "cores": 3}' },
        { idRegistry: 2, materialType: "Кабель", nameManufacturer: "Камкабель", nameMaterial: "Кабель ВВГнг-LS 3х1.5", unit: "м", parametersMaterial: '{"outerDiameter": 9.1, "cores": 3}' },
        { idRegistry: 3, materialType: "Кабель", nameManufacturer: "Электрокабель", nameMaterial: "Кабель КГХЛ 2х4.0", unit: "м", parametersMaterial: '{"outerDiameter": 12.5, "cores": 2}' },
        { idRegistry: 4, materialType: "Металлорукав", nameManufacturer: "Промрукав", nameMaterial: "Металлорукав РЗ-Ц-15 в ПВХ", unit: "м", parametersMaterial: '{"innerDiameter": 14.7, "outerDiameter": 18.2}' },
        { idRegistry: 5, materialType: "Металлорукав", nameManufacturer: "Промрукав", nameMaterial: "Металлорукав РЗ-Ц-20 в ПВХ", unit: "м", parametersMaterial: '{"innerDiameter": 19.5, "outerDiameter": 23.6}' },
        { idRegistry: 6, materialType: "Металлорукав", nameManufacturer: "ДКС", nameMaterial: "Металлорукав стальной оцинкованный d25", unit: "м", parametersMaterial: '{"innerDiameter": 24.0, "outerDiameter": 28.0}' }
    ];

    // Переменные для хранения объектов таблиц Tabulator
    let globalTable;
    let projectTable;

    // 2. НАСТРОЙКА МОДАЛЬНОГО ОКНА (ОТКРЫТИЕ / ЗАКРЫТИЕ)
    const mModal = document.getElementById("materials-project-modal");
    const btnOpenMaterials = document.getElementById("btn-open-materials-project");
    const btnCloseMaterials = document.getElementById("btn-close-materials-modal");

    if (btnOpenMaterials && mModal) {
        btnOpenMaterials.onclick = () => {
            mModal.style.display = "block";
            
            // Инициализируем таблицы только при первом открытии окна, чтобы они правильно посчитали свои размеры
            if (!globalTable || !projectTable) {
                initTables();                
            }
            loadProjectAvailableMaterials()
        };
    }

    if (btnCloseMaterials && mModal) {
        btnCloseMaterials.onclick = () => {
            mModal.style.display = "none";
        };
    }

    // 3. ИНИЦИАЛИЗАЦИЯ ТАБЛИЦ TABULATOR
    function initTables() {
        // Конфигурация колонок 
        const commonColumns = [
            {formatter: "rowSelection", titleFormatter: "rowSelection", width: 40, hoversort: false, headerSort: false}, // Чекбоксы для выбора строк
            {title: "Название материала", field: "nameMaterial", widthGrow: 3, headerFilter: false},
            {title: "Производитель", field: "nameManufacturer", widthGrow: 1, headerFilter: false}
        ];

        // Левая таблица (Все материалы из БД)
        globalTable = new Tabulator("#table-global-materials", {
            data: [], 
            layout: "fitColumns",
            height: "100%",
            selectable: true, 
            columns: commonColumns,
            placeholder: "Данные не найдены"
        });

        loadGlobalMaterials();

        // Правая таблица (Материалы проекта — изначально пустая)
        projectTable = new Tabulator("#table-project-materials", {
            data: currentProjectAvailableMaterials, 
            layout: "fitColumns",
            height: "100%",
            selectable: true,
            columns: commonColumns,
            placeholder: "Добавьте материалы в проект..."
        });
        // Подключаем логику к кнопкам переноса сразу после создания таблиц
        initTransferButtons();
        initFilterEvents();
    }

    // 4. ЛОГИКА КНОПОК ПЕРЕНОСА (ДОБАВИТЬ / УДАЛИТЬ)
    function initTransferButtons() {
        const btnAdd = document.getElementById("btn-transfer-to-project");
        const btnRemove = document.getElementById("btn-transfer-from-project");
        const btnSave = document.getElementById("btn-save-materials-project");

        // Кнопка Добавить ➔
        if (btnAdd) {
            btnAdd.onclick = () => {
                const selectedRowsData = globalTable.getSelectedData(); 
                const currentProjectData = projectTable.getData();

                selectedRowsData.forEach(item => {
                    // Проверяем защиту от дубликатов по idRegistry
                    const isExist = currentProjectData.some(p => p.idMaterialsRegistry === item.idMaterialsRegistry);
                    if (!isExist) {
                        projectTable.addData([item]); 
                    }
                });
                globalTable.deselectRow(); // Снимаем выделение слева для красоты
            };
        }

        // Кнопка ✕ Удалить
        if (btnRemove) {
            btnRemove.onclick = () => {
                const selectedRows = projectTable.getSelectedRows(); // Находим выделенные строки справа
                selectedRows.forEach(row => {
                    row.delete(); // Стираем выделенные строки из правой таблицы
                });
            };
        }

        // Кнопка 💾 Сохранить и применить
        if (btnSave) {
            btnSave.onclick = async () => {
                const finalMaterialsList = projectTable.getData();

                await saveProjectAvailableMaterials(finalMaterialsList);  
            };
        }
    }

    // 5. ДИНАМИЧЕСКОЕ ЗАПОЛНЕНИЕ СЕЛЕКТОРОВ ФИЛЬТРОВ
    function fillFiltersOptions(materialsList) {
        const typeSelect = document.getElementById("modal-filter-type");
        const manSelect = document.getElementById("modal-filter-manufacturer");

        // 2. Очищаем старые списки, чтобы они не дублировались при повторном открытии окна
        typeSelect.innerHTML = '<option value="">Все типы</option>';
        manSelect.innerHTML = '<option value="">Все производители</option>';

        // Вытаскиваем уникальные значения типов и производителей из нашей тестовой базы данных
        const types = [...new Set(materialsList.map(m => m.materialType))];
        const manufacturers = [...new Set(materialsList.map(m => m.nameManufacturer))];

        // Заполняем фильтр типов
        types.forEach(t => {
            const opt = document.createElement("option");
            opt.value = t;
            opt.textContent = t;
            typeSelect.appendChild(opt);
        });

        // Заполняем фильтр производителей
        manufacturers.forEach(m => {
            const opt = document.createElement("option");
            opt.value = m;
            opt.textContent = m;
            manSelect.appendChild(opt);
        });
    }

    // 6. ЛОГИКА РАБОТЫ ФИЛЬТРОВ
    function initFilterEvents() {
        const typeSelect = document.getElementById("modal-filter-type");
        const manSelect = document.getElementById("modal-filter-manufacturer");
        const searchInput = document.getElementById("modal-search-name");

        function applyFilters() {
            // Сбрасываем старые фильтры в левой таблице
            globalTable.clearFilter();

            const typeValue = typeSelect.value;
            const manValue = manSelect.value;
            const searchValue = searchInput.value.trim().toLowerCase();

            // Применяем фильтр по типу
            if (typeValue) {
                globalTable.addFilter("materialType", "=", typeValue);
            }
            // Применяем фильтр по производителю
            if (manValue) {
                globalTable.addFilter("nameManufacturer", "=", manValue);
            }
            // Применяем текстовый поиск по названию
            if (searchValue) {
                globalTable.addFilter("nameMaterial", "like", searchValue);
            }
        }

        // Слушаем изменения в элементах фильтрации
        typeSelect.onchange = applyFilters;
        manSelect.onchange = applyFilters;
        searchInput.oninput = applyFilters;
    }

    //Загрузка материалов из БД
    async function loadGlobalMaterials(){
        try{
            const response = await fetch('/api/materialRegistry/allMaterials');
            if(!response.ok){
                throw new Error(`Ощибка cервера: ${response.status}`)
            }            
            const materialsRegistry = await response.json();
           
            globalTable.setData(materialsRegistry);
            // Передаем данные в фильтры, чтобы они наполнились уникальными значениями
            fillFiltersOptions(materialsRegistry);
        } catch(error){
            console.error("Не удалось загрузить материалы:", error);
            // проверить на возможные ошибки !!!
           // globalTable.setPlaceholder("Ошибка при загрузке данных. Попробуйте позже.");
        }
    }

    //Сохранение материалов в данном проекте в БД 
    async function saveProjectAvailableMaterials(materialsList){
        try{
            const preparedData = materialsList.map(item => {
                return{
                    id: item.id || 0, 
                    idProject: currentProjectId,
                    idMaterialsRegistry: item.idMaterialsRegistry,
                    parameterMaterial: item.parameterMaterial || "{}",
                    materialType: item.materialType,
                    nameMaterial: item.nameMaterial,
                    nameManufacturer: item.nameManufacturer
                }
            })

            const response = await fetch(`/api/ProjectAvailableMaterials/save-batch`, {
                method: 'POST',
                headers: {
                    'Content-Type': "application/json"
                },
                body: JSON.stringify(preparedData)
            });

            if(!response.ok){
                throw new Error(`Ошибка cервера: ${response.status}`)
            }

            alert("Материалы проекта успешно сохранены в базе данных!");
            //закрытие модального окна
            if (mModal) {
                mModal.style.display = "none";
            }

        } catch(error){
            console.error("Не удалось сохранить материалы проекта:", error);
            alert("Произошла ошибка при сохранении материалов. Попробуйте еще раз.");
        }
    }
});