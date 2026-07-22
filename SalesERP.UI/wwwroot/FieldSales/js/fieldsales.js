// Para birimi formatlama
function formatMoney(value) {
    const amount = Number(value) || 0;

    return amount.toLocaleString("tr-TR", {
        style: "currency",
        currency: "TRY"
    });
}

// Global toast bildirim sistemi
function showToast(title, subtitle, type = "success") {
    const container = document.getElementById("toastContainer");
    if (!container) return;

    const toast = document.createElement("div");
    toast.className = "fs-toast";

    const iconSvg = type === "success"
        ? '<svg fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><path stroke-linecap="round" stroke-linejoin="round" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z"/></svg>'
        : '<svg fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><circle cx="12" cy="12" r="10"/><path d="M12 16v-4M12 8h.01"/></svg>';

    toast.innerHTML = `
        <div class="toast-icon ${type}">${iconSvg}</div>
        <div>
            <div class="toast-title">${title}</div>
            <div class="toast-route">${subtitle}</div>
        </div>`;

    container.appendChild(toast);

    setTimeout(() => {
        toast.classList.add("hiding");
        setTimeout(() => toast.remove(), 320);
    }, 2800);
}

// Müşteri grid ve tablo görünümü
let isTableLoaded = false;

function toggleLayoutView(viewMode) {
    const grid = document.getElementById("cardGrid");
    const table = document.getElementById("tableWrap");
    const gridButton = document.getElementById("viewGrid");
    const listButton = document.getElementById("viewList");

    if (!grid || !table) return;

    if (viewMode === "list") {
        if (!isTableLoaded) {
            loadCustomerTable(table);
        }

        grid.classList.add("d-none");
        table.classList.remove("d-none");

        if (gridButton && listButton) {
            gridButton.classList.remove("active");
            listButton.classList.add("active");
        }

        return;
    }

    if (viewMode === "grid") {
        grid.classList.remove("d-none");
        table.classList.add("d-none");

        if (gridButton && listButton) {
            gridButton.classList.add("active");
            listButton.classList.remove("active");
        }
    }
}

// Mevcut filtreleri koruyarak tablo görünümünü getirir
async function loadCustomerTable(table) {
    table.innerHTML = `
        <div class="text-center p-5 text-secondary">
            <div class="spinner-border spinner-border-sm me-2" role="status"></div>
            Yükleniyor...
        </div>`;

    try {
        const url = new URL(
            "/FieldSales/Customer/GetCustomTable",
            window.location.origin
        );

        url.search = window.location.search;

        const response = await fetch(url, {
            method: "GET",
            headers: {
                "X-Requested-With": "XMLHttpRequest"
            }
        });

        if (!response.ok) {
            throw new Error(
                `Müşteri tablosu alınamadı. HTTP ${response.status}`
            );
        }

        table.innerHTML = await response.text();
        isTableLoaded = true;
    } catch (error) {
        table.innerHTML = `
            <div class="text-center text-danger p-5">
                Müşteri verileri yüklenirken bir hata oluştu!
            </div>`;
    }
}

// Global filtre temizleme
function clearFilters() {
    const searchInput = document.getElementById("searchInput");
    const categoryFilter = document.getElementById("categoryFilter");
    const cityFilter = document.getElementById("cityFilter");
    const districtFilter = document.getElementById("districtFilter");
    const pageInput = document.querySelector(
        '#filterForm input[name="Page"]'
    );
    const filterForm = document.getElementById("filterForm");

    if (searchInput) searchInput.value = "";
    if (categoryFilter) categoryFilter.value = "";
    if (cityFilter) cityFilter.value = "";

    if (districtFilter) {
        districtFilter.innerHTML =
            '<option value="">Tüm ilçeler</option>';
    }

    if (pageInput) pageInput.value = "1";

    if (filterForm) {
        filterForm.requestSubmit();
    }
}

// Sonuç alanı AJAX ile yenilendiği için olayları document üzerinden dinle.
// Böylece yeni oluşturulan Grid/Liste ve Temizle düğmeleri de çalışır.
document.addEventListener("click", function (event) {
    const layoutButton = event.target.closest("[data-layout-view]");
    if (layoutButton) {
        toggleLayoutView(layoutButton.dataset.layoutView);
        return;
    }

    if (event.target.closest("#clearFiltersButton")) {
        clearFilters();
    }
});
