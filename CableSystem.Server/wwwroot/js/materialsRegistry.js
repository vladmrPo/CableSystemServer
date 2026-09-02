/* ============================================================================
   СПРАВОЧНИК МАТЕРИАЛОВ — логика страницы materialsRegistry2.html (оформление v2)

   Куда положить файл:  wwwroot/js/materialsRegistry2.js
   На диске в этой папке лежит рядом с HTML.

   Оформление:
     слева  — категория (вместо первого селекта «тип материала»);
     сверху — компактная форма; название собирается само;
     снизу  — таблица каталога занимает основную высоту.

   Контракт API совпадает с materialsRegistry.js / backend_dump.txt.
   Все места, где нужен бэкенд, помечены:
       // >>> ЗАПРОС К БД: <метод> <адрес> <<<
============================================================================ */

document.addEventListener("DOMContentLoaded", () => {

    const API = "/api";
    const USE_MOCK_DATA = false;

    const EP = {
        manufacturers:      `${API}/catalog/manufacturers`,
        cableTypes:         `${API}/catalog/cableTypes`,
        cableProperties:    `${API}/catalog/cableProperties`,
        conduitTypes:       `${API}/catalog/conduitTypes`,
        conduitSizes:       `${API}/catalog/conduitSizes`,
        materialTypes:      `${API}/catalog/materialTypes`,
        units:              `${API}/catalog/units`,
        createCable:        `${API}/materialRegistry/cable`,
        createConduit:      `${API}/materialRegistry/conduit`,
        createFastener:     `${API}/materialRegistry/fastener`,
        allMaterials:       `${API}/materialRegistry/allMaterials`
    };

    const NEW_VALUE = "__new__";
    const MANUAL_VALUE = "__manual__";

    const TYPE_LABELS = {
        cable: "Кабель",
        conduit: "Металлорукав",
        fastener_kit: "Крепёж (комплектный)",
        fastener_single: "Крепёж (одиночный)"
    };

    const FORM_TYPES = [
        { code: "cable",    label: "Кабель" },
        { code: "conduit",  label: "Металлорукав" },
        { code: "fastener", label: "Крепёж" }
    ];

    const FALLBACK_UNITS = [
        { id: 1, abbreviatation: "м",       fullName: "метр" },
        { id: 2, abbreviatation: "шт",      fullName: "штука" },
        { id: 3, abbreviatation: "компл.",  fullName: "комплект" },
        { id: 4, abbreviatation: "упак.",   fullName: "упаковка" }
    ];

    const DEFAULT_UNIT_BY_TYPE = {
        cable: "м",
        conduit: "м",
        fastener: "шт."
    };

    const MOCK_MANUFACTURERS = [
        { id: 1, nameManufacturer: "Камкабель" },
        { id: 2, nameManufacturer: "Электрокабель" },
        { id: 3, nameManufacturer: "Промрукав" },
        { id: 4, nameManufacturer: "ДКС" },
        { id: 5, nameManufacturer: "Экопласт" }
    ];

    const MOCK_CABLE_TYPES = [
        { id: 1, typeValue: "ВВГнг-LS" },
        { id: 2, typeValue: "ВВГнг-FRLS" },
        { id: 3, typeValue: "КПСнг-FRLS" },
        { id: 4, typeValue: "КГХЛ" }
    ];

    const MOCK_CABLE_PROPERTIES = [
        { id: 1, pairCount: null, coreCount: 3, crossSection: 1.5 },
        { id: 2, pairCount: null, coreCount: 3, crossSection: 2.5 },
        { id: 3, pairCount: null, coreCount: 5, crossSection: 4 },
        { id: 4, pairCount: 1,    coreCount: 2, crossSection: 0.75 },
        { id: 5, pairCount: 2,    coreCount: 2, crossSection: 0.5 }
    ];

    const MOCK_CONDUIT_TYPES = [
        { id: 1, typeValue: "РЗ-ЦП-нг" },
        { id: 2, typeValue: "РЗ-Ц-Х" },
        { id: 3, typeValue: "МРПИнг" }
    ];

    const MOCK_CONDUIT_SIZES = [
        { id: 1, sizeValue: 15 },
        { id: 2, sizeValue: 20 },
        { id: 3, sizeValue: 25 },
        { id: 4, sizeValue: 32 }
    ];

    const MOCK_FASTENER_TYPES = [
        { code: "fastener_single", typeName: "Одиночный — нужны саморезы, дюбели и пр." },
        { code: "fastener_kit",    typeName: "Комплектный — всё необходимое в комплекте" }
    ];

    const MOCK_MATERIALS = [
        { idMaterialsRegistry: 1, materialType: "cable",           nameMaterial: "Кабель ВВГнг-LS 3х2.5",           nameManufacturer: "Камкабель",     sku: "КК-0325" },
        { idMaterialsRegistry: 2, materialType: "cable",           nameMaterial: "Кабель КПСнг-FRLS 1x2x0.75",      nameManufacturer: "Электрокабель", sku: "ЭК-1075" },
        { idMaterialsRegistry: 3, materialType: "conduit",         nameMaterial: "Металлорукав РЗ-ЦП-нг 20 в ПВХ",  nameManufacturer: "Промрукав",     sku: "ПР-2020" },
        { idMaterialsRegistry: 4, materialType: "fastener_single", nameMaterial: "Скоба однолапковая СМ-20",        nameManufacturer: "ДКС",           sku: "ДКС-СМ20" },
        { idMaterialsRegistry: 5, materialType: "fastener_kit",    nameMaterial: "Хомут с дюбелем, комплект 25 мм", nameManufacturer: "Экопласт",      sku: "ЭП-Х25" }
    ];

    const mockCreated = [];
    let mockIdCounter = 1000;
    const nextMockId = () => ++mockIdCounter;

    const LOOKUPS = {
        manufacturer: {
            selectId: "mat-manufacturer",
            placeholder: "Выберите…",
            newLabel: "Добавить нового производителя",
            modalTitle: "Новый производитель",
            getUrl: EP.manufacturers,
            postUrl: EP.manufacturers,
            valueKey: "id",
            labelOf: item => item.nameManufacturer,
            fields: [
                { name: "nameManufacturer", label: "Наименование производителя", type: "text", maxlength: 255, placeholder: "Напр.: Камкабель" }
            ],
            toDto: v => ({ nameManufacturer: v.nameManufacturer }),
            validate: v => v.nameManufacturer ? null : "Введите наименование производителя.",
            sameAs: (item, v) => norm(item.nameManufacturer) === norm(v.nameManufacturer),
            mock: MOCK_MANUFACTURERS,
            items: []
        },
        cableType: {
            selectId: "mat-cable-type",
            placeholder: "Выберите…",
            newLabel: "Добавить новый тип кабеля",
            modalTitle: "Новый тип кабеля",
            getUrl: EP.cableTypes,
            postUrl: EP.cableTypes,
            valueKey: "id",
            labelOf: item => item.typeValue,
            fields: [
                { name: "typeValue", label: "Обозначение типа кабеля", type: "text", maxlength: 64, placeholder: "Напр.: ВВГнг-LS" }
            ],
            toDto: v => ({ typeValue: v.typeValue }),
            validate: v => v.typeValue ? null : "Введите обозначение типа кабеля.",
            sameAs: (item, v) => norm(item.typeValue) === norm(v.typeValue),
            mock: MOCK_CABLE_TYPES,
            items: []
        },
        cableProperties: {
            selectId: "mat-cable-props",
            placeholder: "Выберите…",
            newLabel: null,
            manualLabel: "✎ Ввести параметры вручную…",
            modalTitle: "Новые параметры кабеля",
            getUrl: EP.cableProperties,
            postUrl: EP.cableProperties,
            valueKey: "id",
            labelOf: cablePropertiesLabel,
            fields: [
                { name: "pairCount",    label: "Количество пар (если есть)", type: "number", step: "1",    min: "0" },
                { name: "coreCount",    label: "Количество жил",             type: "number", step: "1",    min: "1" },
                { name: "crossSection", label: "Сечение жил, мм²",           type: "number", step: "0.01", min: "0" }
            ],
            toDto: v => ({
                pairCount: v.pairCount === "" ? null : toInt(v.pairCount),
                coreCount: toInt(v.coreCount),
                crossSection: toFloat(v.crossSection)
            }),
            validate: v => {
                if (!toInt(v.coreCount)) return "Укажите количество жил.";
                if (toFloat(v.crossSection) === null) return "Укажите сечение жил.";
                return null;
            },
            sameAs: (item, v) => {
                const dto = LOOKUPS.cableProperties.toDto(v);
                return (item.pairCount ?? null) === dto.pairCount
                    && item.coreCount === dto.coreCount
                    && Number(item.crossSection) === dto.crossSection;
            },
            mock: MOCK_CABLE_PROPERTIES,
            items: []
        },
        conduitType: {
            selectId: "mat-conduit-type",
            placeholder: "Выберите…",
            newLabel: "Добавить новый тип металлорукава",
            modalTitle: "Новый тип металлорукава",
            getUrl: EP.conduitTypes,
            postUrl: EP.conduitTypes,
            valueKey: "id",
            labelOf: item => item.typeValue,
            fields: [
                { name: "typeValue", label: "Обозначение типа металлорукава", type: "text", maxlength: 32, placeholder: "Напр.: РЗ-ЦП-нг" }
            ],
            toDto: v => ({ typeValue: v.typeValue }),
            validate: v => v.typeValue ? null : "Введите обозначение типа металлорукава.",
            sameAs: (item, v) => norm(item.typeValue) === norm(v.typeValue),
            mock: MOCK_CONDUIT_TYPES,
            items: []
        },
        conduitSize: {
            selectId: "mat-conduit-size",
            placeholder: "Выберите…",
            newLabel: "Добавить новый размер",
            modalTitle: "Новый номинальный размер металлорукава",
            getUrl: EP.conduitSizes,
            postUrl: EP.conduitSizes,
            valueKey: "id",
            labelOf: item => `${item.sizeValue}`,
            fields: [
                { name: "sizeValue", label: "Номинальный размер (целое число)", type: "number", step: "1", min: "1", placeholder: "Напр.: 20" }
            ],
            toDto: v => ({ sizeValue: toInt(v.sizeValue) }),
            validate: v => toInt(v.sizeValue) ? null : "Укажите номинальный размер целым числом.",
            sameAs: (item, v) => item.sizeValue === toInt(v.sizeValue),
            mock: MOCK_CONDUIT_SIZES,
            items: []
        },
        /* newLabel: null — код крепежа зашит в switch бэкенда.
           Новый код попадёт в «Неизвестный тип материала», пока switch не расширят. */
        fastenerType: {
            selectId: "mat-fastener-kind",
            placeholder: "Выберите…",
            newLabel: null,
            modalTitle: "Новый тип крепежа",
            getUrl: EP.materialTypes,
            postUrl: EP.materialTypes,
            valueKey: "code",
            labelOf: item => item.typeName,
            filterItems: list => (list || []).filter(t => String(t.code || "").startsWith("fastener")),
            fields: [
                { name: "code",     label: "Код типа (латиницей, без пробелов)", type: "text", maxlength: 64, placeholder: "Напр.: fastener_clamp" },
                { name: "typeName", label: "Название для пользователя",          type: "text", maxlength: 128, placeholder: "Напр.: Хомут с дюбелем" }
            ],
            toDto: v => ({ code: v.code, typeName: v.typeName }),
            validate: v => {
                if (!v.code) return "Введите код типа.";
                if (!/^[a-z0-9_]+$/.test(v.code)) return "Код должен состоять из латинских строчных букв, цифр и подчёркиваний.";
                if (!v.typeName) return "Введите название типа.";
                return null;
            },
            sameAs: (item, v) => norm(item.code) === norm(v.code),
            mock: MOCK_FASTENER_TYPES,
            items: []
        }
    };

    let materialsTable = null;
    let units = [];
    let activeLookupKey = null;
    let nameIsManual = false;

    const el = {
        type: document.getElementById("mat-type"),
        commonTop: document.getElementById("fields-common-top"),
        commonBottom: document.getElementById("fields-common-bottom"),
        groupCable: document.getElementById("fields-cable"),
        groupConduit: document.getElementById("fields-conduit"),
        groupFastener: document.getElementById("fields-fastener"),
        cablePropsManual: document.getElementById("fields-cable-props-manual"),
        unit: document.getElementById("mat-unit"),
        btnSave: document.getElementById("btn-save-material"),
        btnReset: document.getElementById("btn-reset-material"),
        btnReload: document.getElementById("btn-reload-materials"),
        debugPanel: document.getElementById("debug-panel"),
        debugJson: document.getElementById("debug-json"),
        debugToggle: document.getElementById("debug-toggle"),
        mockBanner: document.getElementById("mock-banner"),
        count: document.getElementById("materials-count"),
        formHint: document.getElementById("form-empty-hint"),
        namePreview: document.getElementById("name-preview"),
        nameInput: document.getElementById("mat-name"),
        catHint: document.getElementById("filter-cat-hint"),

        modalOverlay: document.getElementById("lookup-modal-overlay"),
        modalTitle: document.getElementById("lookup-modal-title"),
        modalFields: document.getElementById("lookup-modal-fields"),
        modalError: document.getElementById("lookup-modal-error"),
        modalList: document.getElementById("lookup-modal-list"),
        modalCount: document.getElementById("lookup-modal-count"),
        modalSearch: document.getElementById("lookup-modal-search"),
        modalSave: document.getElementById("lookup-modal-save"),
        modalCancel: document.getElementById("lookup-modal-cancel"),
        modalClose: document.getElementById("lookup-modal-close")
    };

    init();

    async function init() {
        if (USE_MOCK_DATA && el.mockBanner) el.mockBanner.style.display = "block";
        if (el.debugPanel) el.debugPanel.style.display = "block";

        showFieldsForType("");
        bindFormEvents();
        bindCategoryNav();
        bindLookupSelects();
        bindLookupAddButtons();
        bindNameAuto();
        bindModalEvents();
        bindBackLink();
        initMaterialsTable();
        initFilterEvents();

        await Promise.all([
            loadAllLookups(),
            loadUnits(),
            loadAllMaterials()
        ]);
    }

    async function loadAllLookups() {
        await Promise.all(Object.keys(LOOKUPS).map(loadLookup));
    }

    /** >>> ЗАПРОС К БД: GET <cfg.getUrl> <<< */
    async function loadLookup(key) {
        const cfg = LOOKUPS[key];
        let list;
        if (USE_MOCK_DATA) {
            list = cfg.mock.slice();
        } else {
            list = await fetchJson(cfg.getUrl, `справочник «${cfg.modalTitle}»`);
            if (list === null) {
                setSelectPlaceholder(cfg.selectId, "— не удалось загрузить —");
                cfg.items = [];
                return;
            }
        }
        cfg.items = cfg.filterItems ? cfg.filterItems(list) : list;
        fillLookupSelect(key);
    }

    function fillLookupSelect(key) {
        const cfg = LOOKUPS[key];
        const select = document.getElementById(cfg.selectId);
        if (!select) return;

        const previous = select.value;
        select.innerHTML = "";
        select.appendChild(makeOption("", cfg.placeholder));
        cfg.items.forEach(item => {
            select.appendChild(makeOption(String(item[cfg.valueKey]), cfg.labelOf(item)));
        });
        if (cfg.manualLabel) {
            select.appendChild(makeOption(MANUAL_VALUE, cfg.manualLabel));
        }
        const stillExists = Array.from(select.options).some(o => o.value === previous);
        select.value = stillExists ? previous : "";
        select.dataset.prevValue = select.value;
    }

    function bindLookupSelects() {
        Object.keys(LOOKUPS).forEach(key => {
            const cfg = LOOKUPS[key];
            const select = document.getElementById(cfg.selectId);
            if (!select) return;

            select.addEventListener("change", () => {
                if (select.value === NEW_VALUE) {
                    select.value = select.dataset.prevValue || "";
                    openLookupModal(key);
                    return;
                }
                select.dataset.prevValue = select.value;
                if (key === "cableProperties") {
                    toggleCablePropsManual(select.value === MANUAL_VALUE);
                }
                suggestName();
            });
        });
    }

    function bindLookupAddButtons() {
        document.querySelectorAll(".lookup-add").forEach(btn => {
            btn.addEventListener("click", () => {
                const key = btn.dataset.lookup;
                if (key && LOOKUPS[key]) openLookupModal(key);
            });
        });
    }

    function toggleCablePropsManual(show) {
        if (!el.cablePropsManual) return;
        el.cablePropsManual.style.display = show ? "block" : "none";
        if (!show) {
            ["mat-pair-count", "mat-core-count", "mat-cross-section"].forEach(clearField);
        }
        suggestName();
    }

    function cablePropertiesLabel(item) {
        const cross = Number(item.crossSection);
        const base = item.pairCount
            ? `${item.pairCount}×${item.coreCount}×${cross}`
            : `${item.coreCount}×${cross}`;
        return `${base} мм²`;
    }

    async function loadUnits() {
        if (USE_MOCK_DATA) {
            units = FALLBACK_UNITS.slice();
        } else {
            const list = await fetchJson(EP.units, "единицы измерения");
            units = (list && list.length) ? list : FALLBACK_UNITS.slice();
            if (!list) {
                console.warn("GET /api/catalog/units недоступен — использую FALLBACK_UNITS.");
            }
        }

        const select = el.unit;
        if (!select) return;
        select.innerHTML = "";
        units.forEach(u => {
            const label = u.fullName ? `${u.abbreviatation} — ${u.fullName}` : u.abbreviatation;
            select.appendChild(makeOption(String(u.id), label));
        });
    }

    function applyDefaultUnit(typeCode) {        
        if (!el.unit) return;
        const wanted = DEFAULT_UNIT_BY_TYPE[typeCode];
        if (!wanted) return;
        const found = units.find(u => norm(u.abbreviatation) === norm(wanted));
        el.unit.value = found ? String(found.id) : (units[0] ? String(units[0].id) : "");
    }

    function bindModalEvents() {
        if (!el.modalOverlay) return;
        el.modalClose.addEventListener("click", closeLookupModal);
        el.modalCancel.addEventListener("click", closeLookupModal);
        el.modalSave.addEventListener("click", saveLookupValue);
        el.modalOverlay.addEventListener("click", event => {
            if (event.target === el.modalOverlay) closeLookupModal();
        });
        document.addEventListener("keydown", event => {
            if (event.key === "Escape" && isModalOpen()) closeLookupModal();
        });
        el.modalFields.addEventListener("keydown", event => {
            if (event.key === "Enter") {
                event.preventDefault();
                saveLookupValue();
            }
        });
        el.modalSearch.addEventListener("input", () => {
            if (activeLookupKey) renderModalList(activeLookupKey, el.modalSearch.value);
        });
    }

    function isModalOpen() {
        return el.modalOverlay && el.modalOverlay.classList.contains("open");
    }

    function openLookupModal(key) {
        const cfg = LOOKUPS[key];
        activeLookupKey = key;
        el.modalTitle.textContent = cfg.modalTitle;
        buildModalFields(cfg);
        hideModalError();
        el.modalSearch.value = "";
        renderModalList(key, "");
        el.modalOverlay.classList.add("open");
        const firstInput = el.modalFields.querySelector("input");
        if (firstInput) firstInput.focus();
    }

    function closeLookupModal() {
        el.modalOverlay.classList.remove("open");
        activeLookupKey = null;
    }

    function buildModalFields(cfg) {
        el.modalFields.innerHTML = "";
        cfg.fields.forEach(field => {
            const wrapper = document.createElement("div");
            wrapper.className = "field";
            const label = document.createElement("label");
            label.textContent = field.label;
            const input = document.createElement("input");
            input.type = field.type || "text";
            input.id = modalFieldId(field.name);
            if (field.maxlength) input.maxLength = field.maxlength;
            if (field.step) input.step = field.step;
            if (field.min) input.min = field.min;
            if (field.placeholder) input.placeholder = field.placeholder;
            label.htmlFor = input.id;
            wrapper.appendChild(label);
            wrapper.appendChild(input);
            el.modalFields.appendChild(wrapper);
        });
    }

    const modalFieldId = name => `lookup-field-${name}`;

    function readModalFields(cfg) {
        const values = {};
        cfg.fields.forEach(field => {
            const input = document.getElementById(modalFieldId(field.name));
            values[field.name] = input ? String(input.value).trim() : "";
        });
        return values;
    }

    function renderModalList(key, searchText) {
        const cfg = LOOKUPS[key];
        const search = norm(searchText);
        const visible = cfg.items.filter(item => !search || norm(cfg.labelOf(item)).includes(search));
        el.modalCount.textContent = cfg.items.length;
        el.modalList.innerHTML = "";
        if (!visible.length) {
            const li = document.createElement("li");
            li.className = "empty";
            li.textContent = cfg.items.length ? "Ничего не найдено" : "Справочник пуст";
            el.modalList.appendChild(li);
            return;
        }
        visible.forEach(item => {
            const li = document.createElement("li");
            li.textContent = cfg.labelOf(item);
            li.addEventListener("click", () => {
                const select = document.getElementById(cfg.selectId);
                if (select) {
                    select.value = String(item[cfg.valueKey]);
                    select.dataset.prevValue = select.value;
                }
                closeLookupModal();
                suggestName();
            });
            el.modalList.appendChild(li);
        });
    }

    function showModalError(text) {
        el.modalError.textContent = text;
        el.modalError.style.display = "block";
    }

    function hideModalError() {
        el.modalError.style.display = "none";
        el.modalError.textContent = "";
    }

    async function saveLookupValue() {
        if (!activeLookupKey) return;
        const key = activeLookupKey;
        const cfg = LOOKUPS[key];
        const values = readModalFields(cfg);
        const error = cfg.validate(values);
        if (error) { showModalError(error); return; }

        const duplicate = cfg.items.find(item => cfg.sameAs(item, values));
        if (duplicate) {
            const select = document.getElementById(cfg.selectId);
            if (select) {
                select.value = String(duplicate[cfg.valueKey]);
                select.dataset.prevValue = select.value;
            }
            closeLookupModal();
            suggestName();
            return;
        }

        hideModalError();
        el.modalSave.disabled = true;
        try {
            const newValue = await createLookupItem(cfg, values);
            await loadLookup(key);
            const select = document.getElementById(cfg.selectId);
            if (select) {
                select.value = String(newValue);
                select.dataset.prevValue = select.value;
                if (key === "cableProperties") toggleCablePropsManual(false);
            }
            closeLookupModal();
            suggestName();
        } catch (err) {
            console.error("Не удалось сохранить значение справочника:", err);
            showModalError("Не удалось сохранить: " + (err.message || err));
        } finally {
            el.modalSave.disabled = false;
        }
    }

    /** >>> ЗАПРОС К БД: POST <cfg.postUrl> <<< */
    async function createLookupItem(cfg, values) {
        const dto = cfg.toDto(values);
        if (USE_MOCK_DATA) {
            const isStringKey = cfg.valueKey === "code";
            const newValue = isStringKey ? dto.code : nextMockId();
            cfg.mock.push(Object.assign({}, dto, { [cfg.valueKey]: newValue }));
            console.log(`POST ${cfg.postUrl} (тестовый режим)`, dto);
            return newValue;
        }

        const response = await fetch(cfg.postUrl, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(dto)
        });
        if (!response.ok) {
            const text = await response.text();
            throw new Error(text || `HTTP ${response.status}`);
        }
        const raw = (await response.text()).trim();
        if (cfg.valueKey === "code") return dto.code;
        const id = parseInt(raw, 10);
        if (Number.isNaN(id) || id === 0) {
            throw new Error("Сервер не вернул id новой записи (получено: " + raw + ").");
        }
        return id;
    }

    const CAT_NAV_KEY = "materialsRegistry2.catNavCollapsed";

    function bindCategoryNav() {
        document.querySelectorAll(".cat-btn").forEach(btn => {
            btn.addEventListener("click", () => {
                const code = btn.dataset.type;
                console.log("Кликнули на тип:", code, "Элемент селекта:", el.unit, "Доступные единицы:", units);
                if (el.type) el.type.value = code;
                nameIsManual = false;
                showFieldsForType(code);
                applyDefaultUnit(code);
                suggestName(true);
                applyCatalogFilters();
            });
        });

        const toggle = document.getElementById("btn-toggle-cat");
        if (toggle) {
            let collapsed = false;
            try { collapsed = localStorage.getItem(CAT_NAV_KEY) === "1"; } catch (err) { /* ignore */ }
            setCatNavCollapsed(collapsed);
            toggle.addEventListener("click", () => {
                const workspace = document.querySelector(".workspace");
                setCatNavCollapsed(!(workspace && workspace.classList.contains("cat-collapsed")));
            });
        }
    }

    function setCatNavCollapsed(collapsed) {
        const workspace = document.querySelector(".workspace");
        const toggle = document.getElementById("btn-toggle-cat");
        if (workspace) workspace.classList.toggle("cat-collapsed", collapsed);
        try { localStorage.setItem(CAT_NAV_KEY, collapsed ? "1" : "0"); } catch (err) { /* ignore */ }
        if (toggle) {
            toggle.textContent = collapsed ? "›" : "‹";
            toggle.title = collapsed ? "Показать категории" : "Скрыть категории";
            toggle.setAttribute("aria-expanded", collapsed ? "false" : "true");
        }
        updateCollapsedCatHint();
        if (materialsTable) {
            requestAnimationFrame(() => materialsTable.redraw(true));
        }
    }

    function updateCollapsedCatHint() {
        const hint = document.getElementById("cat-collapsed-hint");
        if (!hint) return;
        const typeCode = getStr("mat-type");
        const label = (FORM_TYPES.find(t => t.code === typeCode) || {}).label;
        hint.textContent = label || "Категория";
    }

    function bindFormEvents() {
        if (el.btnSave) el.btnSave.addEventListener("click", saveNewMaterial);
        if (el.btnReset) {
            el.btnReset.addEventListener("click", () => {
                resetForm();
                setDebugText("JSON появится здесь после нажатия «Добавить».");
            });
        }
        if (el.btnReload) el.btnReload.addEventListener("click", loadAllMaterials);
        if (el.debugToggle) {
            el.debugToggle.addEventListener("change", () => {
                el.debugJson.style.display = el.debugToggle.checked ? "block" : "none";
            });
        }

        [
            "mat-cable-outer-d", "mat-pair-count", "mat-core-count", "mat-cross-section",
            "mat-conduit-inner-d", "mat-conduit-outer-d",
            "mat-fastener-min-d", "mat-fastener-max-d", "mat-fastener-package"
        ].forEach(id => {
            const node = document.getElementById(id);
            if (node) node.addEventListener("input", () => suggestName());
        });
    }

    function bindNameAuto() {
        if (!el.nameInput) return;
        el.nameInput.addEventListener("input", () => {
            nameIsManual = true;
            updateNamePreview();
        });
    }

    function selectedOptionText(selectId) {
        const select = document.getElementById(selectId);
        if (!select || !select.value || select.value === NEW_VALUE || select.value === MANUAL_VALUE) return "";
        const opt = select.options[select.selectedIndex];
        return opt ? opt.textContent.trim() : "";
    }

    function cablePropsTextForName() {
        const selected = getStr("mat-cable-props");
        if (selected === MANUAL_VALUE) {
            const pair = getStr("mat-pair-count");
            const core = getStr("mat-core-count");
            const cross = getStr("mat-cross-section");
            if (!core && !cross) return "";
            return pair ? `${pair}×${core}×${cross}` : `${core}×${cross}`;
        }
        return selectedOptionText("mat-cable-props").replace(" мм²", "");
    }

    function buildSuggestedName() {
        const typeCode = getStr("mat-type");
        const man = selectedOptionText("mat-manufacturer");
        if (typeCode === "cable") {
            const t = selectedOptionText("mat-cable-type");
            const props = cablePropsTextForName();
            const d = getStr("mat-cable-outer-d");
            return ["Кабель", t, props, d ? `Ø${d}` : "", man].filter(Boolean).join(" ");
        }
        if (typeCode === "conduit") {
            const t = selectedOptionText("mat-conduit-type");
            const size = selectedOptionText("mat-conduit-size");
            const inner = getStr("mat-conduit-inner-d");
            const outer = getStr("mat-conduit-outer-d");
            const d = inner && outer ? `Ø${inner}/${outer}` : (outer ? `Ø${outer}` : "");
            return ["Металлорукав", t, size, d, man].filter(Boolean).join(" ");
        }
        if (typeCode === "fastener") {
            const kind = selectedOptionText("mat-fastener-kind");
            const minD = getStr("mat-fastener-min-d");
            const maxD = getStr("mat-fastener-max-d");
            const d = minD && maxD ? `Ø${minD}–${maxD}` : "";
            return ["Крепёж", kind, d, man].filter(Boolean).join(" ");
        }
        return "";
    }

    function suggestName(force) {
        const suggested = buildSuggestedName();
        if (el.nameInput && suggested && (!nameIsManual || force)) {
            el.nameInput.value = suggested;
            if (force) nameIsManual = false;
        }
        updateNamePreview();
    }

    function updateNamePreview() {
        if (!el.namePreview) return;
        const suggested = buildSuggestedName();
        if (!suggested) {
            el.namePreview.style.display = "none";
            return;
        }
        el.namePreview.style.display = "block";
        el.namePreview.textContent = nameIsManual
            ? `Автоназвание было бы: ${suggested}`
            : `Название: ${suggested}`;
    }

    function showFieldsForType(typeCode) {
        document.querySelectorAll(".cat-btn").forEach(btn => {
            btn.classList.toggle("active", btn.dataset.type === typeCode);
        });

        const groups = {
            cable: el.groupCable,
            conduit: el.groupConduit,
            fastener: el.groupFastener
        };
        Object.keys(groups).forEach(key => {
            if (groups[key]) groups[key].style.display = (key === typeCode) ? "block" : "none";
        });

        toggleCablePropsManual(false);

        const showCommon = typeCode ? "block" : "none";
        if (el.commonTop) el.commonTop.style.display = showCommon;
        if (el.commonBottom) el.commonBottom.style.display = showCommon;
        if (el.formHint) el.formHint.style.display = typeCode ? "none" : "block";
        if (el.btnSave) el.btnSave.disabled = !typeCode;

        const label = (FORM_TYPES.find(t => t.code === typeCode) || {}).label;
        if (el.catHint) {
            el.catHint.textContent = label ? ` · категория «${label}»` : "";
        }
        updateCollapsedCatHint();
    }

    function collectCommon() {
        const manufacturerId = getInt("mat-manufacturer");
        const nameMaterial = getStr("mat-name");
        const unitId = getInt("mat-unit");

        if (!manufacturerId) { alert("Выберите производителя."); return null; }
        if (!nameMaterial) { alert("Укажите название материала."); return null; }
        if (!unitId) { alert("Выберите единицу измерения."); return null; }

        return {
            id: 0,
            idRegistry: 0,
            manufacturerId: manufacturerId,
            nameMaterial: nameMaterial,
            sku: getStr("mat-sku"),
            unitId: unitId
        };
    }

    async function resolveCablePropertiesId() {
        const cfg = LOOKUPS.cableProperties;
        const selected = getStr(cfg.selectId);
        if (!selected) {
            alert("Выберите параметры кабеля или введите их вручную.");
            return null;
        }
        if (selected !== MANUAL_VALUE) return parseInt(selected, 10);

        const values = {
            pairCount: getStr("mat-pair-count"),
            coreCount: getStr("mat-core-count"),
            crossSection: getStr("mat-cross-section")
        };
        const error = cfg.validate(values);
        if (error) { alert(error); return null; }

        const duplicate = cfg.items.find(item => cfg.sameAs(item, values));
        if (duplicate) return duplicate.id;

        try {
            const newId = await createLookupItem(cfg, values);
            await loadLookup("cableProperties");
            return newId;
        } catch (err) {
            console.error("Не удалось создать параметры кабеля:", err);
            alert("Не удалось сохранить параметры кабеля.\n" + (err.message || err));
            return null;
        }
    }

    /** >>> ЗАПРОС К БД: POST /api/materialRegistry/{cable|conduit|fastener} <<< */
    async function saveNewMaterial() {
        const typeCode = getStr("mat-type");
        if (!typeCode) { alert("Выберите категорию слева."); return; }

        const common = collectCommon();
        if (!common) return;

        el.btnSave.disabled = true;
        try {
            let url = null;
            let dto = null;

            if (typeCode === "cable") {
                const cableTypeId = getInt("mat-cable-type");
                const outerDiameterMm = getFloat("mat-cable-outer-d");
                if (!cableTypeId) { alert("Выберите тип кабеля."); return; }
                if (outerDiameterMm === null) { alert("Укажите внешний диаметр."); return; }
                const cablePropertiesId = await resolveCablePropertiesId();
                if (!cablePropertiesId) return;
                url = EP.createCable;
                dto = Object.assign({}, common, {
                    materialType: "cable",
                    cableTypeId: cableTypeId,
                    cablePropertiesId: cablePropertiesId,
                    outerDiameterMm: outerDiameterMm,
                    sku: common.sku || null
                });
            } else if (typeCode === "conduit") {
                const conduitTypeId = getInt("mat-conduit-type");
                const conduitSizeId = getInt("mat-conduit-size");
                const innerDiameterMm = getFloat("mat-conduit-inner-d");
                const outerDiameterMm = getFloat("mat-conduit-outer-d");
                if (!conduitTypeId) { alert("Выберите тип металлорукава."); return; }
                if (!conduitSizeId) { alert("Выберите номинальный размер."); return; }
                if (innerDiameterMm === null) { alert("Укажите внутренний диаметр."); return; }
                if (outerDiameterMm === null) { alert("Укажите внешний диаметр."); return; }
                if (innerDiameterMm > outerDiameterMm) {
                    alert("Внутренний диаметр не может быть больше внешнего.");
                    return;
                }
                url = EP.createConduit;
                dto = Object.assign({}, common, {
                    materialType: "conduit",
                    conduitTypeId: conduitTypeId,
                    conduitSizeId: conduitSizeId,
                    innerDiameterMm: innerDiameterMm,
                    outerDiameterMm: outerDiameterMm,
                    sku: common.sku || null
                });
            } else if (typeCode === "fastener") {
                const kind = getStr("mat-fastener-kind");
                const minDiameter = getFloat("mat-fastener-min-d");
                const maxDiameter = getFloat("mat-fastener-max-d");
                const packageQuantity = getInt("mat-fastener-package");
                if (!kind) { alert("Выберите тип крепежа."); return; }
                if (minDiameter === null) { alert("Укажите минимальный диаметр."); return; }
                if (maxDiameter === null) { alert("Укажите максимальный диаметр."); return; }
                if (minDiameter > maxDiameter) {
                    alert("Минимальный диаметр не может быть больше максимального.");
                    return;
                }
                if (!packageQuantity) { alert("Укажите количество штук в упаковке."); return; }
                url = EP.createFastener;
                dto = Object.assign({}, common, {
                    materialType: kind,
                    minDiameter: minDiameter,
                    maxDiameter: maxDiameter,
                    packageQuantity: packageQuantity,
                    sku: common.sku || null
                });
            } else {
                alert("Неизвестный тип материала.");
                return;
            }

            await postMaterial(url, dto);
        } finally {
            el.btnSave.disabled = !getStr("mat-type");
        }
    }

    async function postMaterial(url, dto) {
        showDebug(`ЗАПРОС  POST ${url}`, dto);
        console.log(`POST ${url}`, dto);

        if (USE_MOCK_DATA) {
            const fakeId = nextMockId();
            mockCreated.push({
                idMaterialsRegistry: fakeId,
                materialType: dto.materialType,
                nameMaterial: dto.nameMaterial,
                nameManufacturer: manufacturerNameById(dto.manufacturerId),
                sku: dto.sku,
                parameterMaterial: "{}"
            });
            showDebug(`ЗАПРОС  POST ${url}`, dto, "ОТВЕТ (имитация сервера)", fakeId);
            alert("Тестовый режим: материал добавлен только в таблицу на странице.");
            resetForm();
            await loadAllMaterials();
            return;
        }

        try {
            const response = await fetch(url, {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(dto)
            });
            if (!response.ok) {
                const text = await response.text();
                throw new Error(text || `HTTP ${response.status}`);
            }
            const raw = (await response.text()).trim();
            const newId = parseInt(raw, 10);
            showDebug(`ЗАПРОС  POST ${url}`, dto, "ОТВЕТ сервера (id в materials_registry)", raw);
            alert(Number.isNaN(newId)
                ? "Материал добавлен в справочник."
                : `Материал добавлен в справочник. id = ${newId}`);
            resetForm();
            await loadAllMaterials();
        } catch (err) {
            console.error("Ошибка при сохранении материала:", err);
            showDebug(`ЗАПРОС  POST ${url}`, dto, "ОШИБКА", String(err.message || err));
            alert("Не удалось сохранить материал.\n" + (err.message || err));
        }
    }

    function manufacturerNameById(id) {
        const found = LOOKUPS.manufacturer.items.find(m => m.id === id);
        return found ? found.nameManufacturer : "—";
    }

    function resetForm() {
        const typeCode = getStr("mat-type");
        [
            "mat-manufacturer", "mat-name", "mat-sku",
            "mat-cable-type", "mat-cable-props", "mat-pair-count", "mat-core-count",
            "mat-cross-section", "mat-cable-outer-d",
            "mat-conduit-type", "mat-conduit-size", "mat-conduit-inner-d", "mat-conduit-outer-d",
            "mat-fastener-kind", "mat-fastener-min-d", "mat-fastener-max-d", "mat-fastener-package"
        ].forEach(clearField);

        nameIsManual = false;
        showFieldsForType(typeCode);
        applyDefaultUnit(typeCode);
        suggestName(true);
    }

    function clearField(id) {
        const node = document.getElementById(id);
        if (!node) return;
        node.value = "";
        if (node.tagName === "SELECT") node.dataset.prevValue = "";
    }

    function makeOption(value, text) {
        const option = document.createElement("option");
        option.value = value;
        option.textContent = text;
        return option;
    }

    function setSelectPlaceholder(selectId, text) {
        const select = document.getElementById(selectId);
        if (!select) return;
        select.innerHTML = "";
        select.appendChild(makeOption("", text));
    }

    function getStr(id) {
        const node = document.getElementById(id);
        return node ? String(node.value).trim() : "";
    }

    function getInt(id) { return toInt(getStr(id)); }
    function getFloat(id) { return toFloat(getStr(id)); }

    function toInt(raw) {
        if (raw === "" || raw === null || raw === undefined) return null;
        const num = parseInt(raw, 10);
        return Number.isNaN(num) ? null : num;
    }

    function toFloat(raw) {
        if (raw === "" || raw === null || raw === undefined) return null;
        const num = parseFloat(String(raw).replace(",", "."));
        return Number.isNaN(num) ? null : num;
    }

    const norm = value => String(value ?? "").trim().toLowerCase();

    async function fetchJson(url, whatFor) {
        try {
            const response = await fetch(url);
            if (!response.ok) throw new Error(`HTTP ${response.status}`);
            const data = await response.json();
            if (!Array.isArray(data)) {
                throw new Error("Ожидался массив, пришёл объект. Проверьте, что в контроллере стоит await.");
            }
            return data;
        } catch (err) {
            console.error(`Не удалось загрузить ${whatFor} (${url}):`, err);
            return null;
        }
    }

    function initMaterialsTable() {
        materialsTable = new Tabulator("#table-all-materials", {
            data: [],
            layout: "fitColumns",
            height: "100%",
            placeholder: "Данные не найдены",
            columns: [
                { title: "ID", field: "idMaterialsRegistry", width: 70, hozAlign: "center" },
                {
                    title: "Тип",
                    field: "materialType",
                    widthGrow: 1,
                    formatter: cell => TYPE_LABELS[cell.getValue()] || cell.getValue() || ""
                },
                { title: "Название", field: "nameMaterial", widthGrow: 3 },
                { title: "Производитель", field: "nameManufacturer", widthGrow: 1 },
                {
                    title: "Артикул",
                    field: "sku",
                    widthGrow: 1,
                    formatter: cell => cell.getValue() || "—"
                }
            ]
        });
    }

    /** >>> ЗАПРОС К БД: GET /api/materialRegistry/allMaterials <<< */
    async function loadAllMaterials() {
        if (!materialsTable) return;

        if (USE_MOCK_DATA) {
            const data = MOCK_MATERIALS.concat(mockCreated);
            materialsTable.setData(data);
            fillFiltersOptions(data);
            updateCount(data.length);
            applyCatalogFilters();
            return;
        }

        const materials = await fetchJson(EP.allMaterials, "список материалов");
        if (materials === null) {
            materialsTable.setData([]);
            updateCount(0);
            alert("Не удалось загрузить список материалов. Проверьте, запущен ли сервер.");
            return;
        }
        materialsTable.setData(materials);
        fillFiltersOptions(materials);
        updateCount(materials.length);
        applyCatalogFilters();
    }

    function updateCount(n) {
        if (el.count) el.count.textContent = n;
    }

    function fillFiltersOptions(materialsList) {
        const manSelect = document.getElementById("filter-manufacturer");
        if (!manSelect) return;
        manSelect.innerHTML = '<option value="">Все</option>';
        const manufacturers = [...new Set((materialsList || []).map(m => m.nameManufacturer).filter(Boolean))];
        manufacturers.forEach(name => manSelect.appendChild(makeOption(name, name)));
    }

    function applyCatalogFilters() {
        if (!materialsTable) return;
        materialsTable.clearFilter();

        const typeCode = getStr("mat-type");
        const manSelect = document.getElementById("filter-manufacturer");
        const searchInput = document.getElementById("filter-search");
        const manValue = manSelect ? manSelect.value : "";
        const searchValue = searchInput ? searchInput.value.trim().toLowerCase() : "";

        if (typeCode === "cable" || typeCode === "conduit") {
            materialsTable.addFilter("materialType", "=", typeCode);
        } else if (typeCode === "fastener") {
            materialsTable.addFilter(data => String(data.materialType || "").startsWith("fastener"));
        }
        if (manValue) materialsTable.addFilter("nameManufacturer", "=", manValue);
        if (searchValue) {
            materialsTable.addFilter(data => {
                const name = String(data.nameMaterial || "").toLowerCase();
                const sku = String(data.sku || "").toLowerCase();
                return name.includes(searchValue) || sku.includes(searchValue);
            });
        }
    }

    function initFilterEvents() {
        const manSelect = document.getElementById("filter-manufacturer");
        const searchInput = document.getElementById("filter-search");
        if (manSelect) manSelect.onchange = applyCatalogFilters;
        if (searchInput) searchInput.oninput = applyCatalogFilters;
    }

    function showDebug(requestTitle, requestBody, responseTitle, responseBody) {
        let text = `--- ${requestTitle} ---\n` + JSON.stringify(requestBody, null, 2);
        if (responseTitle) {
            text += `\n\n--- ${responseTitle} ---\n` +
                (typeof responseBody === "string" ? responseBody : JSON.stringify(responseBody, null, 2));
        }
        setDebugText(text);
        if (el.debugToggle) {
            el.debugToggle.checked = true;
            el.debugJson.style.display = "block";
        }
    }

    function setDebugText(text) {
        if (el.debugJson) el.debugJson.textContent = text;
    }

    function bindBackLink() {
        const link = document.getElementById("link-back-journal");
        if (!link) return;
        const projectId = new URLSearchParams(window.location.search).get("projectId");
        if (projectId) {
            link.href = `index.html?projectId=${encodeURIComponent(projectId)}`;
        }
    }
});
