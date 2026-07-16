async function loadTable(url) {
    const container = document.getElementById("tableAjaxContent");
    if (!url || !container) return;

    setTableLoading(true);

    try {
        const response = await fetch(url, {
            headers: {
                "X-Requested-With": "XMLHttpRequest"
            }
        });

        if (!response.ok) {
            showFilterError(getErrorMessage(response.status));
            return;
        }

        const html = await response.text();

        container.innerHTML = html;

        clearFilterError();
        updateTotalBadge();
        history.pushState(null, "", url);
    } catch (error) {
        console.error("Tablo yüklenirken hata:", error);

        showFilterError(
            "Sunucuya ulaşılamadı. Lütfen tekrar deneyin."
        );
    } finally {
        setTableLoading(false);
    }
}

function resolveUrl(source) {
    if (source instanceof HTMLAnchorElement) {
        return source.href;
    }

    if (source instanceof HTMLFormElement) {
        const base =
            source.getAttribute("action") ||
            window.location.pathname;

        const parameters =
            new URLSearchParams(new FormData(source));

        return `${base}?${parameters.toString()}`;
    }

    return null;
}

function getErrorMessage(statusCode) {
    return statusCode === 400
        ? "Girdiğiniz filtre değeri geçersiz."
        : "Filtreleme sırasında bir hata oluştu.";
}

function showFilterError(message) {
    clearFilterError();

    const container = document.getElementById("tableAjaxContent");
    if (!container || !container.parentElement) return;

    const alert = document.createElement("div");

    alert.id = "filterErrorAlert";
    alert.className =
        "alert alert-danger d-flex align-items-center gap-2 mb-3";

    alert.setAttribute("role", "alert");

    alert.innerHTML = `
        <i class="bi bi-exclamation-triangle-fill"></i>
        <span>${message}</span>
    `;

    container.parentElement.insertBefore(alert, container);
}

function clearFilterError() {
    document.getElementById("filterErrorAlert")?.remove();
}

function setTableLoading(isLoading) {
    const container = document.getElementById("tableAjaxContent");
    if (!container) return;

    container.setAttribute(
        "aria-busy",
        isLoading ? "true" : "false"
    );

    container.style.opacity = isLoading ? "0.6" : "1";
    container.style.pointerEvents = isLoading ? "none" : "";
}

function updateTotalBadge() {
    const meta = document.getElementById("tableResultMeta");
    const badge = document.getElementById("totalBadge");

    if (!meta || !badge) return;

    const totalCount = meta.dataset.totalCount || "0";
    badge.textContent = `${totalCount} kayıt`;
}

function synchronizeSearchForm() {
    const parameters =
        new URLSearchParams(window.location.search);

    const searchInput =
        document.getElementById("searchInput");

    const clearButton =
        document.getElementById("searchClearBtn");

    const selectedFields =
        parameters.getAll("SearchFields");

    if (searchInput) {
        searchInput.value =
            parameters.get("Search") || "";
    }

    if (clearButton) {
        clearButton.classList.toggle(
            "d-none",
            !searchInput?.value.trim()
        );
    }

    document
        .querySelectorAll("input[name='SearchFields']")
        .forEach(checkbox => {
            checkbox.checked =
                selectedFields.includes(checkbox.value);
        });
}

async function loadCurrentHistoryPage() {
    const container =
        document.getElementById("tableAjaxContent");

    if (!container) return;

    setTableLoading(true);

    try {
        const response = await fetch(window.location.href, {
            headers: {
                "X-Requested-With": "XMLHttpRequest"
            }
        });

        if (!response.ok) {
            showFilterError(getErrorMessage(response.status));
            return;
        }

        container.innerHTML = await response.text();

        clearFilterError();
        updateTotalBadge();
    } catch (error) {
        console.error(
            "Geçmiş sayfa yüklenirken hata:",
            error
        );

        showFilterError(
            "Veriler yüklenirken bir hata oluştu."
        );
    } finally {
        setTableLoading(false);
    }
}

document.addEventListener("click", async event => {
    const link =
        event.target.closest(".custom-pagination a");

    if (!link) return;

    event.preventDefault();

    const url = resolveUrl(link);

    if (url) {
        await loadTable(url);
    }
});

document.addEventListener("submit", async event => {
    const form = event.target.closest(".search-filter-container form");
    if (!form) return;

    event.preventDefault();

    const input = form.querySelector("#searchInput");
    const searchValue = input?.value.trim() ?? "";

    if (input && input.value.length > 100) {
        showFilterError("Arama metni en fazla 100 karakter olabilir.");
        return;
    }

    const currentParameters = new URLSearchParams(window.location.search);
    const currentSearch = (currentParameters.get("Search") ?? "").trim();

    if (searchValue === "" && currentSearch === "") {
        if (input) input.value = "";
        document.getElementById("searchClearBtn")?.classList.add("d-none");
        return;
    }

    const resolvedUrl = resolveUrl(form);
    if (!resolvedUrl) return;

    const url = new URL(resolvedUrl, window.location.origin);

    if (searchValue === "") {
        url.searchParams.delete("Search");
        if (input) input.value = "";
    } else {
        url.searchParams.set("Search", searchValue);
    }

    await loadTable(url.toString());
});

window.addEventListener("popstate", async () => {
    synchronizeSearchForm();
    await loadCurrentHistoryPage();
});


document.addEventListener("input", async event => {
    if (event.target.id !== "searchInput") return;

    const input = event.target;

    // Space girildiğinde veya normal yazı yazılırken istek gönderme.
    if (input.value !== "") return;

    const currentParameters = new URLSearchParams(window.location.search);
    const currentSearch = (currentParameters.get("Search") ?? "").trim();

    // Zaten aktif arama yoksa tabloyu gereksiz yere yenileme.
    if (currentSearch === "") return;

    const form = input.closest(".search-filter-container form");
    if (!form) return;

    const resolvedUrl = resolveUrl(form);
    if (!resolvedUrl) return;

    const url = new URL(resolvedUrl, window.location.origin);
    url.searchParams.delete("Search");

    await loadTable(url.toString());
});