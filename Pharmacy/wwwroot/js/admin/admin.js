
/* =====================================================
   PHARMACY ADMIN
   File: js/admin/admin.js
===================================================== */

(function () {
    "use strict";

    const PAGE_SIZE = 8;

    const $ = (selector, parent = document) =>
        parent.querySelector(selector);

    const $$ = (selector, parent = document) =>
        Array.from(parent.querySelectorAll(selector));

    function normalize(value) {
        return String(value ?? "").trim().toLowerCase();
    }

    function normalizeTarget(value) {
        return String(value || "").trim().replace(/^#/, "");
    }

    function showToast(message, type = "success") {
        if (window.PharmacyUI?.toast) {
            window.PharmacyUI.toast(message, type);
        } else {
            alert(message);
        }
    }

    function getTableByTarget(target) {
        const id = normalizeTarget(target);
        return id ? document.getElementById(id) : null;
    }

    /* =========================
       TABLE SEARCH & FILTERS
    ========================= */

    function getCellText(row, column) {
        const cell = row.cells[Number(column)];
        return cell ? normalize(cell.textContent) : "";
    }

    function getTableRows(table) {
        const body = $("tbody", table);
        return body ? $$("tr", body) : [];
    }

    function getTableSearch(table) {
        return $$("[data-table-search]").find(input =>
            normalizeTarget(input.dataset.tableSearch) === table.id
        ) || null;
    }

    function getTableFilters(table) {
        return $$("[data-table-filter]").filter(filter =>
            normalizeTarget(filter.dataset.tableTarget) === table.id
        );
    }

    function rowMatchesFilters(row, searchValue, filters) {
        const rowText = normalize(row.textContent);

        if (searchValue && !rowText.includes(searchValue)) {
            return false;
        }

        for (const filter of filters) {
            const value = normalize(filter.value);

            if (!value) continue;

            const column = Number(filter.dataset.filterColumn);

            if (!Number.isInteger(column) || column < 0) continue;

            if (getCellText(row, column) !== value) {
                return false;
            }
        }

        return true;
    }

    function updateTableCount(table, count) {
        const element = $(`[data-table-count="${table.id}"]`);

        if (element) {
            element.textContent = String(count);
        }
    }

    /* =========================
       PAGINATION
    ========================= */

    const tableStates = new Map();

    function getPagination(table) {
        return $(`[data-table-pagination="${table.id}"]`);
    }

    function renderPagination(container, tableId, currentPage, totalPages) {
        container.innerHTML = "";

        if (totalPages <= 1) return;

        const previous = document.createElement("button");
        previous.type = "button";
        previous.className = "pagination-btn";
        previous.textContent = "Previous";
        previous.disabled = currentPage === 1;
        previous.dataset.pageAction = "previous";
        previous.dataset.tableTarget = tableId;
        container.appendChild(previous);

        for (let page = 1; page <= totalPages; page++) {
            const button = document.createElement("button");

            button.type = "button";
            button.className = "pagination-btn";
            button.textContent = String(page);
            button.dataset.page = String(page);
            button.dataset.tableTarget = tableId;

            if (page === currentPage) {
                button.classList.add("active");
                button.setAttribute("aria-current", "page");
            }

            container.appendChild(button);
        }

        const next = document.createElement("button");
        next.type = "button";
        next.className = "pagination-btn";
        next.textContent = "Next";
        next.disabled = currentPage === totalPages;
        next.dataset.pageAction = "next";
        next.dataset.tableTarget = tableId;
        container.appendChild(next);
    }

    function updatePagination(table, rows, currentPage) {
        const pagination = getPagination(table);

        if (!pagination) {
            rows.forEach(row => {
                row.hidden = false;
            });

            return 1;
        }

        const totalPages = Math.max(
            1,
            Math.ceil(rows.length / PAGE_SIZE)
        );

        const page = Math.min(
            Math.max(currentPage, 1),
            totalPages
        );

        const start = (page - 1) * PAGE_SIZE;
        const end = start + PAGE_SIZE;

        rows.forEach((row, index) => {
            row.hidden = index < start || index >= end;
        });

        renderPagination(pagination, table.id, page, totalPages);

        return page;
    }

    function refreshTable(table) {
        if (!table || !table.id) return;

        const searchInput = getTableSearch(table);
        const filters = getTableFilters(table);

        const searchValue = normalize(
            searchInput ? searchInput.value : ""
        );

        const allRows = getTableRows(table);

        const filteredRows = allRows.filter(row =>
            rowMatchesFilters(row, searchValue, filters)
        );

        allRows.forEach(row => {
            row.hidden = !filteredRows.includes(row);
        });

        updateTableCount(table, filteredRows.length);

        const currentPage = tableStates.get(table.id) || 1;

        const newPage = updatePagination(
            table,
            filteredRows,
            currentPage
        );

        tableStates.set(table.id, newPage);
    }

    function refreshAllTables() {
        $$("table[id]").forEach(refreshTable);
    }

    /* =========================
       SEARCH EVENTS
    ========================= */

    function initTableSearch() {
        document.addEventListener("input", event => {
            const input = event.target.closest("[data-table-search]");
            if (!input) return;

            const table = getTableByTarget(input.dataset.tableSearch);
            if (!table) return;

            tableStates.set(table.id, 1);
            refreshTable(table);
        });
    }

    /* =========================
       FILTER EVENTS
    ========================= */

    function initTableFilters() {
        document.addEventListener("change", event => {
            const filter = event.target.closest("[data-table-filter]");
            if (!filter) return;

            const table = getTableByTarget(filter.dataset.tableTarget);
            if (!table) return;

            tableStates.set(table.id, 1);
            refreshTable(table);
        });
    }

    /* =========================
       PAGINATION EVENTS
    ========================= */

    function initPagination() {
        document.addEventListener("click", event => {
            const button = event.target.closest(
                "[data-page], [data-page-action]"
            );

            if (!button) return;

            const tableId = normalizeTarget(button.dataset.tableTarget);
            const table = getTableByTarget(tableId);

            if (!table) return;

            let page = tableStates.get(tableId) || 1;

            if (button.dataset.page) {
                page = Number(button.dataset.page);
            } else if (button.dataset.pageAction === "next") {
                page++;
            } else if (button.dataset.pageAction === "previous") {
                page--;
            }

            if (!Number.isInteger(page) || page < 1) return;

            tableStates.set(tableId, page);
            refreshTable(table);
        });
    }

    /* =========================
       CLEAR FILTERS
    ========================= */

    function clearTableFilters(table) {
        const searchInput = getTableSearch(table);

        if (searchInput) {
            searchInput.value = "";
        }

        getTableFilters(table).forEach(filter => {
            filter.value = "";
        });

        tableStates.set(table.id, 1);
        refreshTable(table);
    }

    function initClearFilters() {
        document.addEventListener("click", event => {
            const button = event.target.closest("[data-clear-filters]");
            if (!button) return;

            const targetId = button.dataset.tableTarget;

            if (targetId) {
                const table = getTableByTarget(targetId);
                if (table) clearTableFilters(table);
                return;
            }

            $$("table[id]").forEach(clearTableFilters);
        });
    }

    /* =========================
       ROW SELECTION
    ========================= */

    function updateSelectedCount() {
        const selectedRows = $$("[data-row-select]:checked");

        $$("[data-selected-count]").forEach(element => {
            element.textContent = String(selectedRows.length);
        });
    }

    function updateSelectAllState(table) {
        const selectAll = $("[data-select-all]", table);
        if (!selectAll) return;

        const checkboxes = $$("[data-row-select]", table);

        const checkedCount = checkboxes.filter(
            checkbox => checkbox.checked
        ).length;

        selectAll.checked =
            checkboxes.length > 0 &&
            checkedCount === checkboxes.length;

        selectAll.indeterminate =
            checkedCount > 0 &&
            checkedCount < checkboxes.length;
    }

    function initRowSelection() {
        document.addEventListener("change", event => {
            const selectAll = event.target.closest("[data-select-all]");

            if (selectAll) {
                const table = selectAll.closest("table");
                if (!table) return;

                $$("[data-row-select]", table).forEach(checkbox => {
                    checkbox.checked = selectAll.checked;
                });

                selectAll.indeterminate = false;
                updateSelectedCount();
                return;
            }

            const rowCheckbox = event.target.closest("[data-row-select]");
            if (!rowCheckbox) return;

            const table = rowCheckbox.closest("table");

            if (table) updateSelectAllState(table);

            updateSelectedCount();
        });
    }

    /* =========================
       ORDER STATUS
    ========================= */

    function getStatusClass(status) {
        const value = normalize(status);

        const classes = {
            pending: "warning",
            confirmed: "info",
            preparing: "info",
            outfordelivery: "info",
            delivered: "success",
            cancelled: "danger"
        };

        return classes[value] || "secondary";
    }

    function updateStatusBadge(select) {
        const row = select.closest("tr");
        if (!row) return;

        const badge = $("[data-status-badge]", row);
        if (!badge) return;

        const status = select.value;
        const statusLabel = status === "OutForDelivery"
            ? "Out For Delivery"
            : status;

        badge.textContent = statusLabel;
        badge.className = "badge";
        badge.classList.add(`badge-${getStatusClass(status)}`);
        badge.dataset.status = status;
    }
    function updateOrderStatistics(table) {
        const rows = $$("[data-order-row]", table);

        let pending = 0;
        let processing = 0;
        let delivered = 0;

        rows.forEach(row => {
            const select = $("[data-order-status]", row);
            if (!select) return;

            const status = select.value;

            if (status === "Pending") {
                pending++;
            } else if (
                ["Confirmed", "Preparing", "OutForDelivery"].includes(status)
            ) {
                processing++;
            } else if (status === "Delivered") {
                delivered++;
            }
        });

        const statistics = document.getElementById("ordersStatistics");
        if (!statistics) return;

        $('[data-order-stat="total"]', statistics).textContent = rows.length;
        $('[data-order-stat="pending"]', statistics).textContent = pending;
        $('[data-order-stat="processing"]', statistics).textContent = processing;
        $('[data-order-stat="delivered"]', statistics).textContent = delivered;
    }

    function initOrderStatus() {
        document.addEventListener("change", async event => {
            const select = event.target.closest("[data-order-status]");
            if (!select) return;

            const table = select.closest("#ordersTable");

            const oldStatus = select.dataset.previousValue ?? select.value;

            if (!select.dataset.previousValue) {
                select.dataset.previousValue = oldStatus;
            }

            const newStatus = select.value;

            const token = document.querySelector(
                'input[name="__RequestVerificationToken"]'
            )?.value;

            if (!table || !token || !table.dataset.updateStatusUrl) {
                select.value = oldStatus;
                showToast("Unable to update order status.", "error");
                return;
            }

            select.disabled = true;

            try {
                const response = await fetch(table.dataset.updateStatusUrl, {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/x-www-form-urlencoded"
                    },
                    body: new URLSearchParams({
                        id: select.dataset.orderId,
                        status: newStatus,
                        __RequestVerificationToken: token
                    })
                });

                const result = await response.json().catch(() => null);

                if (!response.ok || !result?.success) {
                    throw new Error(
                        result?.message || "Failed to update status."
                    );
                }

                select.dataset.previousValue = newStatus;

                updateStatusBadge(select);

                updateOrderStatistics(table);

                refreshTable(table);

                showToast(
                    result.message || "Order status updated successfully.",
                    "success"
                );
            }
            catch (error) {
                select.value = oldStatus;
                showToast(
                    error.message || "Failed to update status.",
                    "error"
                );
            }
            finally {
                select.disabled = false;
            }
        });
    }

    /* =========================
       TABLE INITIALIZATION
    ========================= */

    function initTables() {
        $$("table[id]").forEach(table => {
            tableStates.set(table.id, 1);
            refreshTable(table);
        });

        updateSelectedCount();
    }

    window.PharmacyAdmin = {
        refreshTable,
        refreshAllTables,
        updateSelectedCount,
        updateStatusBadge,
        clearTableFilters
    };

    function init() {
        initTableSearch();
        initTableFilters();
        initPagination();
        initClearFilters();
        initRowSelection();
        initOrderStatus();
        initTables();
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", init);
    } else {
        init();
    }
})();


/* =========================================================
   PHARMACY ADMIN - MEDICINE MODAL
   Multiple Branches and Batches
========================================================= */

(() => {
    "use strict";

    const modal = document.getElementById("addMedicineModal");
    const form = document.getElementById("addMedicineForm");

    if (!modal || !form) return;

    const $ = (selector, parent = document) =>
        parent.querySelector(selector);

    const modalTitle = $("#medicineModalTitle");
    const modalDescription = $("#medicineModalDescription");
    const submitButton = $("#medicineSubmitButton");

    const medicineId = $("#medicineId");
    const formMode = $("#medicineFormMode");

    const nameInput = $("#medicineName");
    const categoryInput = $("#medicineCategory");
    const priceInput = $("#medicinePrice");
    const descriptionInput = $("#medicineDescription");

    const activeInput = $("#medicineIsActive");
    const barcodeInput = $("#medicineBarcode");
    const dosageInput = $("#medicineDosageForm");
    const prescriptionInput = $("#medicineRequiresPrescription");

    const inventoriesContainer = $("#medicineInventoriesContainer");
    const addBranchButton = $("#addMedicineBranchButton");
    const branchOptionsSource = $("#medicineBranchOptionsSource");

    const originalAction = form.getAttribute("action");

    let branchIndex = 0;

    if (!inventoriesContainer || !branchOptionsSource) {
        console.error("Medicine inventory elements are missing.");
        return;
    }

    function showToast(message, type = "success") {
        if (window.PharmacyUI?.toast) {
            window.PharmacyUI.toast(message, type);
        } else {
            alert(message);
        }
    }

    function getBranchOptions() {
        return Array.from(branchOptionsSource.options)
            .filter(option => option.value);
    }

    function createBranchSelect(selectedBranchId = "") {
        const select = document.createElement("select");

        select.className = "form-control";
        select.required = true;

        const placeholder = document.createElement("option");
        placeholder.value = "";
        placeholder.textContent = "Select branch";
        select.appendChild(placeholder);

        getBranchOptions().forEach(option => {
            const newOption = document.createElement("option");
            newOption.value = option.value;
            newOption.textContent = option.textContent;
            select.appendChild(newOption);
        });

        select.value = String(selectedBranchId || "");

        return select;
    }

    function createFormGroup(labelText, input) {
        const group = document.createElement("div");
        group.className = "form-group";

        const label = document.createElement("label");
        label.textContent = labelText;

        group.append(label, input);

        return group;
    }

    /* =========================
       BATCH ROW
    ========================= */

    function createBatchRow(inventoryIndex, batchIndex, batch = {}) {
        const row = document.createElement("div");
        row.className = "medicine-batch-row";

        row.style.cssText = `
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 12px;
            align-items: end;
            margin-bottom: 15px;
            padding: 12px;
            border: 1px solid #e5e7eb;
            border-radius: 8px;
        `;

        const prefix =
            `BranchInventories[${inventoryIndex}].Batches[${batchIndex}]`;

        const idInput = document.createElement("input");
        idInput.type = "hidden";
        idInput.name = `${prefix}.Id`;
        idInput.value = batch.Id || 0;

        const numberInput = document.createElement("input");
        numberInput.type = "text";
        numberInput.name = `${prefix}.BatchNumber`;
        numberInput.className = "form-control";
        numberInput.maxLength = 100;
        numberInput.placeholder = "Enter batch number";
        numberInput.required = true;
        numberInput.value = batch.BatchNumber || "";

        const expiryInput = document.createElement("input");
        expiryInput.type = "date";
        expiryInput.name = `${prefix}.ExpiryDate`;
        expiryInput.className = "form-control";
        expiryInput.required = true;

        if (batch.ExpiryDate) {
            expiryInput.value = String(batch.ExpiryDate).substring(0, 10);
        }

        const quantityInput = document.createElement("input");
        quantityInput.type = "number";
        quantityInput.name = `${prefix}.Quantity`;
        quantityInput.className = "form-control";
        quantityInput.min = "0";
        quantityInput.max = "100000";
        quantityInput.step = "1";
        quantityInput.required = true;
        quantityInput.value = batch.Quantity ?? 0;

        const reservedInfo = document.createElement("small");

        reservedInfo.style.cssText = `
            grid-column: 1 / -1;
            color: #6b7280;
        `;

        reservedInfo.textContent =
            `Reserved Quantity: ${batch.ReservedQuantity ?? 0}`;

        row.append(
            idInput,
            createFormGroup("Batch Number", numberInput),
            createFormGroup("Expiry Date", expiryInput),
            createFormGroup("Total Quantity", quantityInput),
            reservedInfo
        );

        return row;
    }

    /* =========================
       BRANCH INVENTORY CARD
    ========================= */

    function createInventoryCard(inventory = {}) {
        const currentIndex = branchIndex++;

        const card = document.createElement("div");
        card.className = "medicine-inventory-card";

        card.style.cssText = `
            border: 1px solid #ddd;
            border-radius: 10px;
            padding: 16px;
            margin-bottom: 16px;
        `;

        const prefix = `BranchInventories[${currentIndex}]`;

        const inventoryId = document.createElement("input");
        inventoryId.type = "hidden";
        inventoryId.name = `${prefix}.Id`;
        inventoryId.value = inventory.Id || 0;

        const heading = document.createElement("h5");
        heading.textContent = "Branch";

        const branchSelect = createBranchSelect(inventory.BranchId);
        branchSelect.name = `${prefix}.BranchId`;

        const branchGroup = createFormGroup("Select Branch", branchSelect);

        const batchesHeading = document.createElement("h5");
        batchesHeading.textContent = "Medicine Batches";
        batchesHeading.style.marginTop = "18px";

        const batchesContainer = document.createElement("div");
        batchesContainer.className = "medicine-batches-container";

        const batches = Array.isArray(inventory.Batches)
            ? inventory.Batches
            : [];

        batches.forEach((batch, index) => {
            batchesContainer.appendChild(
                createBatchRow(currentIndex, index, batch)
            );
        });

        if (batches.length === 0) {
            batchesContainer.appendChild(
                createBatchRow(currentIndex, 0)
            );
        }

        const addBatchButton = document.createElement("button");
        addBatchButton.type = "button";
        addBatchButton.className = "btn btn-outline btn-sm";
        addBatchButton.textContent = "+ Add Batch";

        addBatchButton.addEventListener("click", () => {
            const nextIndex = batchesContainer.children.length;

            batchesContainer.appendChild(
                createBatchRow(currentIndex, nextIndex)
            );
        });

        card.append(
            inventoryId,
            heading,
            branchGroup,
            batchesHeading,
            batchesContainer,
            addBatchButton
        );

        return card;
    }

    /* =========================
       INVENTORY MANAGEMENT
    ========================= */

    function clearInventories() {
        inventoriesContainer.innerHTML = "";
        branchIndex = 0;
    }

    function addInventory(inventory = {}) {
        inventoriesContainer.appendChild(createInventoryCard(inventory));
    }

    function getSelectedBranchIds() {
        return Array.from(
            inventoriesContainer.querySelectorAll(
                'select[name$=".BranchId"]'
            )
        )
            .map(select => select.value)
            .filter(Boolean);
    }

    function resetMedicineForm() {
        form.reset();

        medicineId.value = "";
        formMode.value = "Create";

        activeInput.value = "true";
        barcodeInput.value = "";
        dosageInput.value = "";
        prescriptionInput.value = "false";

        clearInventories();
        addInventory();
    }

    /* =========================
       CREATE MODE
    ========================= */

    function setCreateMode() {
        resetMedicineForm();

        form.action = originalAction;

        modalTitle.textContent = "Add New Medicine";
        modalDescription.textContent =
            "Enter medicine details, branches and batches.";

        submitButton.textContent = "Save Medicine";
    }

    /* =========================
       EDIT MODE
    ========================= */

    function setEditMode(button) {
        let inventories;

        try {
            inventories = JSON.parse(
                button.dataset.inventories || "[]"
            );

            if (!Array.isArray(inventories)) {
                throw new Error("Invalid inventory data.");
            }
        } catch (error) {
            console.error("Could not read medicine inventories.", error);
            showToast("Could not load medicine inventory.", "error");
            return;
        }

        form.reset();
        clearInventories();

        medicineId.value = button.dataset.id || "";

        nameInput.value = button.dataset.name || "";
        categoryInput.value = button.dataset.category || "";
        priceInput.value = button.dataset.price || "";
        descriptionInput.value = button.dataset.description || "";

        activeInput.value = button.dataset.active || "true";
        barcodeInput.value = button.dataset.barcode || "";
        dosageInput.value = button.dataset.dosage || "";

        prescriptionInput.value =
            button.dataset.prescription || "false";

        formMode.value = "Edit";
        form.action = "/Medicine/Edit";

        inventories.forEach(inventory => {
            addInventory(inventory);
        });

        if (inventories.length === 0) {
            addInventory();
        }

        modalTitle.textContent = "Edit Medicine";
        modalDescription.textContent =
            "Update medicine details, branches and batches.";

        submitButton.textContent = "Update Medicine";
        modal.classList.add("active");
    }

    /* =========================
       DELETE MEDICINE
    ========================= */

    async function deleteMedicine(button) {
        const id = button.dataset.medicineDelete;

        if (!id) {
            showToast("Medicine ID is missing.", "error");
            return;
        }

        if (!confirm(
            "Are you sure you want to delete this medicine? This action cannot be undone."
        )) {
            return;
        }

        const tokenInput = form.querySelector(
            'input[name="__RequestVerificationToken"]'
        );

        if (!tokenInput?.value) {
            showToast("Anti-forgery token is missing.", "error");
            return;
        }

        const deleteForm = document.createElement("form");
        deleteForm.method = "POST";
        deleteForm.action = "/Medicine/Delete";
        deleteForm.style.display = "none";

        const idInput = document.createElement("input");
        idInput.type = "hidden";
        idInput.name = "id";
        idInput.value = id;

        const token = document.createElement("input");
        token.type = "hidden";
        token.name = "__RequestVerificationToken";
        token.value = tokenInput.value;

        deleteForm.append(idInput, token);
        document.body.appendChild(deleteForm);
        deleteForm.submit();
    }

    /* =========================
       MODAL EVENTS
    ========================= */

    document.addEventListener("click", event => {
        const editButton = event.target.closest("[data-medicine-edit]");

        if (editButton) {
            setEditMode(editButton);
            return;
        }

        const deleteButton = event.target.closest("[data-medicine-delete]");

        if (deleteButton) {
            deleteMedicine(deleteButton);
            return;
        }

        const addButton = event.target.closest(
            '[data-modal-open="addMedicineModal"]'
        );

        if (addButton) {
            setCreateMode();
        }
    });

    /* =========================
       ADD BRANCH
    ========================= */

    addBranchButton?.addEventListener("click", () => {
        const selectedIds = getSelectedBranchIds();

        const availableBranches = getBranchOptions().filter(
            option => !selectedIds.includes(option.value)
        );

        if (availableBranches.length === 0) {
            showToast(
                "All available branches have already been added.",
                "warning"
            );
            return;
        }

        addInventory();
    });

    /* =========================
       FORM VALIDATION
    ========================= */

    form.addEventListener("submit", event => {
        if (!form.reportValidity()) {
            event.preventDefault();
            return;
        }

        const branchSelects = Array.from(
            inventoriesContainer.querySelectorAll(
                'select[name$=".BranchId"]'
            )
        );

        const selectedIds = branchSelects.map(select => select.value);

        if (selectedIds.length === 0) {
            event.preventDefault();
            showToast("Add at least one branch.", "error");
            return;
        }

        if (selectedIds.some(id => !id)) {
            event.preventDefault();
            showToast("Please select a branch for every inventory.", "error");
            return;
        }

        if (new Set(selectedIds).size !== selectedIds.length) {
            event.preventDefault();
            showToast("A branch cannot be selected more than once.", "error");
            return;
        }

        const batchRows = Array.from(
            inventoriesContainer.querySelectorAll(".medicine-batch-row")
        );

        if (batchRows.length === 0) {
            event.preventDefault();
            showToast("Add at least one medicine batch.", "error");
            return;
        }

        const today = new Date();
        today.setHours(0, 0, 0, 0);

        for (const row of batchRows) {
            const idInput = $('input[type="hidden"]', row);
            const expiryInput = $('input[type="date"]', row);
            const quantityInput = $('input[type="number"]', row);
            const numberInput = $('input[type="text"]', row);

            const batchId = Number(idInput?.value || 0);

            if (
                !expiryInput?.value ||
                !numberInput?.value.trim() ||
                quantityInput?.value === ""
            ) {
                event.preventDefault();
                showToast("Complete all batch details.", "error");
                return;
            }

            const expiryDate = new Date(
                `${expiryInput.value}T00:00:00`
            );

            if (
                Number.isNaN(expiryDate.getTime()) ||
                (batchId === 0 && expiryDate <= today)
            ) {
                event.preventDefault();
                showToast(
                    "New batches must have a future expiry date.",
                    "error"
                );
                return;
            }

            const quantity = Number(quantityInput.value);

            if (
                !Number.isInteger(quantity) ||
                quantity < 0 ||
                quantity > 100000
            ) {
                event.preventDefault();
                showToast(
                    "Batch quantity must be between 0 and 100000.",
                    "error"
                );
                return;
            }
        }

        if (formMode.value === "Edit" && !medicineId.value) {
            event.preventDefault();
            showToast("Medicine ID is missing.", "error");
        }
    });
})();


/* =========================================================
   PHARMACY ADMIN - BRANCHES MODULE
   MVC Backend + Leaflet Location Picker
========================================================= */

(() => {
    "use strict";

    const table = document.getElementById("branchesTable");
    const tbody = document.getElementById("branchesTableBody");

    if (!table || !tbody) return;

    const addForm = document.getElementById("addBranchForm");
    const editForm = document.getElementById("editBranchForm");

    const addModal = document.getElementById("addBranchModal");
    const editModal = document.getElementById("editBranchModal");
    const mapModal = document.getElementById("branchMapModal");

    const editId = document.getElementById("editBranchId");

    const mapSearchInput = document.getElementById("branchMapSearch");
    const mapSearchButton = document.getElementById("branchMapSearchButton");
    const confirmMapButton = document.getElementById("confirmBranchMapLocation");

    const addLatitude = document.getElementById("branchLatitude");
    const addLongitude = document.getElementById("branchLongitude");

    const editLatitude = document.getElementById("editBranchLatitude");
    const editLongitude = document.getElementById("editBranchLongitude");

    const addMapStatus = document.getElementById("addBranchMapStatus");
    const editMapStatus = document.getElementById("editBranchMapStatus");

    const addAddress = document.getElementById("branchLocation");
    const editAddress = document.getElementById("editBranchLocation");

    const $ = (selector, parent = document) =>
        parent.querySelector(selector);

    let map = null;
    let marker = null;
    let selectedLocation = null;
    let activeMapForm = null;
    let pendingAddress = "";
    let mapInitialized = false;

    const DEFAULT_CENTER = [30.0444, 31.2357];

    /* =========================
       HELPERS
    ========================= */

    function showToast(message, type = "success") {
        if (window.PharmacyUI?.toast) {
            window.PharmacyUI.toast(message, type);
        } else {
            alert(message);
        }
    }

    function openModal(modal) {
        if (modal) modal.classList.add("active");
    }

    function closeModal(modal) {
        if (modal) modal.classList.remove("active");
    }

    function getToken(form) {
        return form?.querySelector(
            'input[name="__RequestVerificationToken"]'
        )?.value || "";
    }

    function getErrorMessage(result) {
        if (result?.errors) {
            const messages = Object.values(result.errors).flat();

            if (messages.length) {
                return messages.join("\n");
            }
        }

        return result?.message || "Something went wrong.";
    }

    function readProperty(object, camelName, pascalName) {
        return object?.[camelName] ?? object?.[pascalName];
    }

    async function readResponse(response) {
        const contentType = response.headers.get("content-type") || "";

        let result;

        if (contentType.includes("application/json")) {
            result = await response.json();
        } else {
            result = {
                message: await response.text()
            };
        }

        if (!response.ok) {
            throw new Error(getErrorMessage(result));
        }

        return result;
    }

    async function sendRequest(url, method = "GET", form = null) {
        const headers = {
            Accept: "application/json"
        };

        const options = {
            method,
            headers
        };

        if (form) {
            const token = getToken(form);

            if (!token) {
                throw new Error("Anti-forgery token is missing.");
            }

            const formData = new FormData(form);
            const params = new URLSearchParams();

            for (const [key, value] of formData.entries()) {
                if (typeof value === "string") {
                    params.append(key, value);
                }
            }

            headers["Content-Type"] =
                "application/x-www-form-urlencoded; charset=UTF-8";

            headers["RequestVerificationToken"] = token;

            options.body = params.toString();
        }

        const response = await fetch(url, options);
        return await readResponse(response);
    }

    function setField(form, id, value) {
        const field = document.getElementById(id);

        if (field && form?.contains(field)) {
            field.value = value ?? "";
        }
    }

    function resetForm(form) {
        form?.reset();
    }

    function refreshPage() {
        window.location.reload();
    }

    function isValidCoordinates(latitude, longitude) {
        const lat = Number(latitude);
        const lng = Number(longitude);

        if (
            latitude === "" ||
            longitude === "" ||
            !Number.isFinite(lat) ||
            !Number.isFinite(lng) ||
            lat < -90 ||
            lat > 90 ||
            lng < -180 ||
            lng > 180
        ) {
            return false;
        }

        // 0,0 is treated as an unselected placeholder in this application.
        if (lat === 0 && lng === 0) {
            return false;
        }

        return true;
    }

    /* =========================
       TABLE STATS
    ========================= */

    function updateTableStats() {
        const rows = Array.from(
            tbody.querySelectorAll("tr[data-branch-id]")
        );

        const statuses = rows.map(row =>
            row.querySelector("td:nth-child(5)")?.textContent.trim()
        );

        const activeCount = statuses.filter(
            status => status === "Active"
        ).length;

        const inactiveCount = statuses.filter(
            status => status === "Inactive"
        ).length;

        const totalElement = $('[data-branch-stat="total"]');
        const activeElement = $('[data-branch-stat="active"]');
        const inactiveElement = $('[data-branch-stat="inactive"]');
        const badge = document.getElementById("branchesTotalBadge");

        if (totalElement) totalElement.textContent = rows.length;
        if (activeElement) activeElement.textContent = activeCount;
        if (inactiveElement) inactiveElement.textContent = inactiveCount;

        if (badge) {
            badge.textContent = `${rows.length} branches`;
        }
    }

    updateTableStats();

    /* =========================
       MAP INITIALIZATION
    ========================= */

    function initializeMap() {
        if (mapInitialized) return true;

        if (!window.L) {
            showToast(
                "Leaflet could not be loaded. Check your internet connection.",
                "error"
            );
            return false;
        }

        const mapElement = document.getElementById("branchMap");

        if (!mapElement) {
            showToast("Map element was not found.", "error");
            return false;
        }

        map = L.map(mapElement).setView(DEFAULT_CENTER, 11);

        L.tileLayer(
            "https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png",
            {
                maxZoom: 19,
                attribution:
                    '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
            }
        ).addTo(map);

        map.on("click", event => {
            setMapMarker(
                event.latlng.lat,
                event.latlng.lng
            );
        });

        mapInitialized = true;
        return true;
    }

    function setMapMarker(latitude, longitude) {
        if (!map) return;

        const lat = Number(latitude);
        const lng = Number(longitude);

        if (
            !Number.isFinite(lat) ||
            !Number.isFinite(lng) ||
            lat < -90 ||
            lat > 90 ||
            lng < -180 ||
            lng > 180
        ) {
            return;
        }

        selectedLocation = {
            latitude: lat,
            longitude: lng
        };

        if (!marker) {
            marker = L.marker([lat, lng], {
                draggable: true
            }).addTo(map);

            marker.on("dragend", event => {
                const position = event.target.getLatLng();

                selectedLocation = {
                    latitude: position.lat,
                    longitude: position.lng
                };

                pendingAddress = "";
                confirmMapButton.disabled = false;
            });
        } else {
            marker.setLatLng([lat, lng]);
        }

        pendingAddress = "";
        confirmMapButton.disabled = false;
        map.panTo([lat, lng]);
    }

    function removeMapMarker() {
        if (map && marker) {
            map.removeLayer(marker);
        }

        marker = null;
        selectedLocation = null;
        pendingAddress = "";

        if (confirmMapButton) {
            confirmMapButton.disabled = true;
        }
    }

    /* =========================
       MAP OPEN / CLOSE
    ========================= */

    function openMapPicker(formType) {
        if (formType !== "add" && formType !== "edit") return;

        activeMapForm = formType;

        removeMapMarker();

        if (mapSearchInput) {
            mapSearchInput.value = "";
        }

        openModal(mapModal);

        if (!initializeMap()) return;

        const isEdit = formType === "edit";

        const latitudeInput = isEdit ? editLatitude : addLatitude;
        const longitudeInput = isEdit ? editLongitude : addLongitude;

        const latitude = latitudeInput?.value ?? "";
        const longitude = longitudeInput?.value ?? "";

        const hasExistingLocation =
            isValidCoordinates(latitude, longitude);

        setTimeout(() => {
            if (!map) return;

            map.invalidateSize();

            if (hasExistingLocation) {
                setMapMarker(latitude, longitude);
                map.setView(
                    [Number(latitude), Number(longitude)],
                    15
                );
            } else {
                map.setView(DEFAULT_CENTER, 11);
            }
        }, 250);
    }

    function closeMapPicker() {
        closeModal(mapModal);
        activeMapForm = null;
    }

    /* =========================
       MAP SEARCH
    ========================= */

    async function searchMapLocation() {
        const query = mapSearchInput?.value.trim();

        if (!query) {
            showToast("Enter an area or address to search.", "warning");
            return;
        }

        if (!map) {
            showToast("Map is not initialized.", "error");
            return;
        }

        mapSearchButton.disabled = true;
        mapSearchButton.textContent = "Searching...";

        try {
            const url = new URL(
                "https://nominatim.openstreetmap.org/search"
            );

            url.searchParams.set("format", "jsonv2");
            url.searchParams.set("limit", "5");
            url.searchParams.set("addressdetails", "1");
            url.searchParams.set("countrycodes", "eg");
            url.searchParams.set("q", query);

            const response = await fetch(url.toString(), {
                headers: {
                    Accept: "application/json"
                }
            });

            if (!response.ok) {
                throw new Error(
                    "Location search is currently unavailable. Try again later."
                );
            }

            const results = await response.json();

            if (!Array.isArray(results) || results.length === 0) {
                showToast("No matching location was found.", "warning");
                return;
            }

            const result = results[0];

            setMapMarker(
                Number(result.lat),
                Number(result.lon)
            );

            pendingAddress = result.display_name || "";

            map.setView(
                [Number(result.lat), Number(result.lon)],
                16
            );
        } catch (error) {
            showToast(
                error.message || "Could not search for this location.",
                "error"
            );
        } finally {
            mapSearchButton.disabled = false;
            mapSearchButton.textContent = "Search";
        }
    }

    /* =========================
       REVERSE GEOCODING
    ========================= */

    async function getAddressFromCoordinates(latitude, longitude) {
        const url = new URL(
            "https://nominatim.openstreetmap.org/reverse"
        );

        url.searchParams.set("format", "jsonv2");
        url.searchParams.set("lat", String(latitude));
        url.searchParams.set("lon", String(longitude));

        const response = await fetch(url.toString(), {
            headers: {
                Accept: "application/json"
            }
        });

        if (!response.ok) {
            return "";
        }

        const result = await response.json();

        return result.display_name || "";
    }

    /* =========================
       CONFIRM MAP LOCATION
    ========================= */

    async function confirmMapLocation() {
        if (!selectedLocation || !activeMapForm) {
            showToast("Select a location on the map first.", "warning");
            return;
        }

        const isEdit = activeMapForm === "edit";

        const latitudeInput = isEdit ? editLatitude : addLatitude;
        const longitudeInput = isEdit ? editLongitude : addLongitude;
        const addressInput = isEdit ? editAddress : addAddress;
        const statusElement = isEdit ? editMapStatus : addMapStatus;

        const location = {
            latitude: selectedLocation.latitude,
            longitude: selectedLocation.longitude
        };

        confirmMapButton.disabled = true;
        confirmMapButton.textContent = "Saving...";

        try {
            let address = pendingAddress;

            if (!address) {
                try {
                    address = await getAddressFromCoordinates(
                        location.latitude,
                        location.longitude
                    );
                } catch {
                    address = "";
                }
            }

            latitudeInput.value = location.latitude.toFixed(6);
            longitudeInput.value = location.longitude.toFixed(6);

            if (address && addressInput) {
                addressInput.value = address;
            }

            statusElement.textContent =
                `Location selected (${location.latitude.toFixed(6)}, ${location.longitude.toFixed(6)})`;

            closeMapPicker();

            showToast("Branch location selected successfully.");
        } catch (error) {
            showToast(
                error.message || "Could not save the selected location.",
                "error"
            );
        } finally {
            confirmMapButton.disabled = !selectedLocation;
            confirmMapButton.textContent = "Confirm Location";
        }
    }

    /* =========================
       FORM VALIDATION
    ========================= */

    function validateForm(form) {
        if (!form || !form.reportValidity()) {
            return false;
        }

        const latitude = $('[name="Latitude"]', form)?.value ?? "";
        const longitude = $('[name="Longitude"]', form)?.value ?? "";

        if (!isValidCoordinates(latitude, longitude)) {
            showToast(
                "Please select the branch location on the map.",
                "error"
            );
            return false;
        }

        const radiusValue = $('[name="DeliveryRadiusKm"]', form)?.value;
        const feeValue = $('[name="DeliveryFee"]', form)?.value;

        const radius = Number(radiusValue);
        const fee = Number(feeValue);

        if (
            radiusValue === undefined ||
            radiusValue === "" ||
            !Number.isFinite(radius) ||
            radius < 0 ||
            radius > 1000
        ) {
            showToast(
                "Delivery radius must be between 0 and 1000.",
                "error"
            );
            return false;
        }

        if (
            feeValue === undefined ||
            feeValue === "" ||
            !Number.isFinite(fee) ||
            fee < 0 ||
            fee > 100000
        ) {
            showToast(
                "Delivery fee must be between 0 and 100000.",
                "error"
            );
            return false;
        }

        return true;
    }

    /* =========================
       CREATE BRANCH
    ========================= */

    addForm?.addEventListener("submit", async event => {
        event.preventDefault();

        if (!validateForm(addForm)) return;

        const submitButton = $('button[type="submit"]', addForm);

        if (submitButton) submitButton.disabled = true;

        try {
            const result = await sendRequest(
                "/Admin/CreateBranch",
                "POST",
                addForm
            );

            showToast(
                result.message || "Branch created successfully."
            );

            closeModal(addModal);
            refreshPage();
        } catch (error) {
            showToast(
                error.message || "Could not create branch.",
                "error"
            );
        } finally {
            if (submitButton) submitButton.disabled = false;
        }
    });

    /* =========================
       LOAD BRANCH FOR EDIT
    ========================= */

    async function loadBranch(id) {
        try {
            const branch = await sendRequest(
                `/Admin/GetBranch?id=${encodeURIComponent(id)}`
            );

            if (!editForm || !editId) {
                throw new Error("Edit form is missing.");
            }

            const branchId = readProperty(branch, "id", "Id");
            const name = readProperty(branch, "name", "Name");
            const address = readProperty(branch, "address", "Address");
            const phone = readProperty(branch, "phone", "Phone");
            const latitude = readProperty(branch, "latitude", "Latitude");
            const longitude = readProperty(branch, "longitude", "Longitude");
            const deliveryAvailable = readProperty(
                branch,
                "deliveryAvailable",
                "DeliveryAvailable"
            );
            const deliveryRadiusKm = readProperty(
                branch,
                "deliveryRadiusKm",
                "DeliveryRadiusKm"
            );
            const deliveryFee = readProperty(
                branch,
                "deliveryFee",
                "DeliveryFee"
            );
            const isActive = readProperty(branch, "isActive", "IsActive");

            editId.value = branchId ?? "";

            setField(editForm, "editBranchName", name);
            setField(editForm, "editBranchLocation", address);
            setField(editForm, "editBranchPhone", phone);
            setField(editForm, "editBranchLatitude", latitude);
            setField(editForm, "editBranchLongitude", longitude);

            setField(
                editForm,
                "editBranchDeliveryAvailable",
                String(deliveryAvailable ?? true)
            );

            setField(
                editForm,
                "editBranchDeliveryRadius",
                deliveryRadiusKm ?? 0
            );

            setField(
                editForm,
                "editBranchDeliveryFee",
                deliveryFee ?? 0
            );

            setField(
                editForm,
                "editBranchStatus",
                String(isActive ?? true).toLowerCase()
            );

            if (isValidCoordinates(latitude, longitude)) {
                editMapStatus.textContent =
                    `Saved location (${Number(latitude).toFixed(6)}, ${Number(longitude).toFixed(6)})`;
            } else {
                editMapStatus.textContent = "No valid location saved.";
            }

            openModal(editModal);
        } catch (error) {
            showToast(
                error.message || "Could not load branch.",
                "error"
            );
        }
    }

    /* =========================
       UPDATE BRANCH
    ========================= */

    editForm?.addEventListener("submit", async event => {
        event.preventDefault();

        if (!validateForm(editForm)) return;

        if (!editId?.value) {
            showToast("Branch ID is missing.", "error");
            return;
        }

        const submitButton = $('button[type="submit"]', editForm);

        if (submitButton) submitButton.disabled = true;

        try {
            const result = await sendRequest(
                "/Admin/UpdateBranch",
                "POST",
                editForm
            );

            showToast(
                result.message || "Branch updated successfully."
            );

            closeModal(editModal);
            refreshPage();
        } catch (error) {
            showToast(
                error.message || "Could not update branch.",
                "error"
            );
        } finally {
            if (submitButton) submitButton.disabled = false;
        }
    });

    /* =========================
       DEACTIVATE BRANCH
    ========================= */

    async function deactivateBranch(id, button) {
        if (!id) {
            showToast("Branch ID is missing.", "error");
            return;
        }

        if (!confirm(
            "Are you sure you want to deactivate this branch?"
        )) {
            return;
        }

        const token = getToken(addForm) || getToken(editForm);

        if (!token) {
            showToast("Anti-forgery token is missing.", "error");
            return;
        }

        if (button) button.disabled = true;

        try {
            const response = await fetch(
                `/Admin/DeactivateBranch?id=${encodeURIComponent(id)}`,
                {
                    method: "POST",
                    headers: {
                        Accept: "application/json",
                        RequestVerificationToken: token
                    }
                }
            );

            const result = await readResponse(response);

            showToast(
                result.message || "Branch deactivated successfully."
            );

            refreshPage();
        } catch (error) {
            showToast(
                error.message || "Could not deactivate branch.",
                "error"
            );

            if (button) button.disabled = false;
        }
    }

    /* =========================
       TABLE EVENTS
    ========================= */

    tbody.addEventListener("click", event => {
        const editButton = event.target.closest("[data-branch-edit]");

        if (editButton) {
            loadBranch(editButton.dataset.branchEdit);
            return;
        }

        const deactivateButton = event.target.closest(
            "[data-branch-deactivate]"
        );

        if (deactivateButton) {
            deactivateBranch(
                deactivateButton.dataset.branchDeactivate,
                deactivateButton
            );
        }
    });

    /* =========================
       MAP EVENTS
    ========================= */

    document.addEventListener("click", event => {
        const mapOpenButton = event.target.closest("[data-map-open]");

        if (mapOpenButton) {
            openMapPicker(mapOpenButton.dataset.mapOpen);
            return;
        }

        const mapCloseButton = event.target.closest("[data-map-close]");

        if (mapCloseButton) {
            closeMapPicker();
        }
    });

    mapSearchButton?.addEventListener("click", searchMapLocation);

    mapSearchInput?.addEventListener("keydown", event => {
        if (event.key === "Enter") {
            event.preventDefault();
            searchMapLocation();
        }
    });

    confirmMapButton?.addEventListener(
        "click",
        confirmMapLocation
    );

    /* =========================
       MAIN MODAL EVENTS
    ========================= */

    document.addEventListener("click", event => {
        const addButton = event.target.closest(
            '[data-modal-open="addBranchModal"]'
        );

        if (addButton) {
            resetForm(addForm);

            addLatitude.value = "";
            addLongitude.value = "";

            addMapStatus.textContent = "No location selected.";

            openModal(addModal);
            return;
        }

        const closeButton = event.target.closest("[data-modal-close]");

        if (closeButton) {
            const parentModal = closeButton.closest(".modal");

            if (parentModal === addModal || parentModal === editModal) {
                closeModal(parentModal);
            }
        }
    });

})();

/* =========================================================
PHARMACY ADMIN - ORDER DETAILS
========================================================= */

(() => {
    "use strict";

    const table = document.getElementById("ordersTable");
    const modal = document.getElementById("orderDetailsModal");
    const content = document.getElementById("orderDetailsContent");
    const subtitle = document.getElementById("orderDetailsSubtitle");

    if (!table || !modal || !content || !subtitle) return;

    function openModal() {
        modal.classList.add("active");
    }

    function closeModal() {
        modal.classList.remove("active");
    }

    document.addEventListener("click", async event => {
        const viewButton = event.target.closest("[data-order-view]");

        if (viewButton) {
            const orderId = viewButton.dataset.orderView;

            viewButton.disabled = true;
            content.textContent = "Loading order details...";

            openModal();

            try {
                const response = await fetch(
                    `${table.dataset.orderDetailsUrl}?id=${encodeURIComponent(orderId)}`
                );

                const result = await response.json();

                if (!response.ok || !result.success) {
                    throw new Error(result.message || "Could not load order details.");
                }

                const order = result.order;

                subtitle.textContent = `Order #${order.id}`;

                content.replaceChildren();

                function createRow(label, value) {
                    const p = document.createElement("p");
                    const strong = document.createElement("strong");

                    strong.textContent = `${label}: `;
                    p.appendChild(strong);
                    p.appendChild(document.createTextNode(value ?? ""));

                    return p;
                }

                content.appendChild(createRow("Customer", order.customerName));
                content.appendChild(createRow(
                    "Date",
                    new Date(order.createdAt).toLocaleString()
                ));
                content.appendChild(createRow("Branch", order.branchName));

                const address = [
                    order.deliveryCity,
                    order.deliveryStreet,
                    order.deliveryBuilding
                ].filter(Boolean).join(", ");

                content.appendChild(createRow("Delivery Address", address));
                content.appendChild(createRow("Status", order.status));
                content.appendChild(createRow(
                    "Payment",
                    `${order.paymentMethod} - ${order.paymentStatus}`
                ));

                const itemsTitle = document.createElement("h4");
                itemsTitle.textContent = "Order Items";
                content.appendChild(itemsTitle);

                const itemsTable = document.createElement("table");
                itemsTable.className = "admin-table";

                const thead = document.createElement("thead");
                const headerRow = document.createElement("tr");

                ["Medicine", "Quantity", "Unit Price", "Total"].forEach(text => {
                    const th = document.createElement("th");
                    th.textContent = text;
                    headerRow.appendChild(th);
                });

                thead.appendChild(headerRow);
                itemsTable.appendChild(thead);

                const tbody = document.createElement("tbody");

                (order.items ?? []).forEach(item => {
                    const tr = document.createElement("tr");

                    const values = [
                        item.medicineName,
                        item.quantity,
                        `EGP ${Number(item.unitPrice ?? 0).toFixed(2)}`,
                        `EGP ${Number(item.total ?? 0).toFixed(2)}`
                    ];

                    values.forEach(value => {
                        const td = document.createElement("td");
                        td.textContent = value ?? "";
                        tr.appendChild(td);
                    });

                    tbody.appendChild(tr);
                });

                itemsTable.appendChild(tbody);
                content.appendChild(itemsTable);

                const totals = document.createElement("div");

                totals.appendChild(createRow(
                    "Subtotal",
                    `EGP ${Number(order.subTotal ?? 0).toFixed(2)}`
                ));

                totals.appendChild(createRow(
                    "Delivery Fee",
                    `EGP ${Number(order.deliveryFee ?? 0).toFixed(2)}`
                ));

                totals.appendChild(createRow(
                    "Total",
                    `EGP ${Number(order.totalAmount ?? 0).toFixed(2)}`
                ));

                content.appendChild(totals);

                content.appendChild(createRow("Notes", order.notes || "No notes"));
            }
            catch (error) {
                content.textContent = error.message;
            }
            finally {
                viewButton.disabled = false;
            }

            return;
        }

        const closeButton = event.target.closest("[data-modal-close]");

        if (closeButton && closeButton.closest("#orderDetailsModal")) {
            closeModal();
        }
    });

})();