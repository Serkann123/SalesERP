
async function loadTable(url) {
    const response = await fetch(url, { headers: { "X-Requested-With": "XMLHttpRequest" } });
    const html = await response.text();
    document.getElementById("tableAjaxContent").innerHTML = html;
    history.pushState(null, '', url);
}

function resolveUrl(source) {
    if (source instanceof HTMLAnchorElement) return source.href;

    if (source instanceof HTMLFormElement) {
        const base = source.getAttribute("action") || window.location.pathname;
        return `${base}?${new URLSearchParams(new FormData(source))}`;
    }

    return null;
}

document.addEventListener("click", async (e) => {
    const link = e.target.closest(".custom-pagination a");
    if (!link) return;

    e.preventDefault();
    await loadTable(resolveUrl(link));
});

document.addEventListener("submit", async (e) => {
    const form = e.target.closest(".search-filter-container form");
    if (!form) return;

    e.preventDefault();
    await loadTable(resolveUrl(form));
});

window.addEventListener("popstate", async () => {
    const parameters = new URLSearchParams(window.location.search);
    const searchInput = document.getElementById("searchInput");
    const clearButton = document.getElementById("searchClearBtn");
    const selectedFields = parameters.getAll("SearchFields");

    if (searchInput) {
        searchInput.value = parameters.get("Search") || "";
    }

    if (clearButton) {
        clearButton.classList.toggle(
            "d-none",
            !searchInput?.value
        );
    }

    document
        .querySelectorAll("input[name='SearchFields']")
        .forEach(checkbox => {
            checkbox.checked = selectedFields.includes(checkbox.value);
        });

    const response = await fetch(window.location.href, {
        headers: {
            "X-Requested-With": "XMLHttpRequest"
        }
    });

    if (!response.ok) return;

    const html = await response.text();
    document.getElementById("tableAjaxContent").innerHTML = html;
});


// Arama kutusundaki metin tamamen silindiğinde otomatik başa dönme
document.addEventListener("input", async (e) => {
    // Sadece bizim arama inputumuz tetiklendiğinde çalış
    if (e.target.id !== "searchInput") return;

    // Eğer inputun içi tamamen boşaltıldıysa
    if (e.target.value.trim() === "") {
        // Form elementini buluyoruz
        const form = e.target.closest(".search-filter-container form");
        if (!form) return;

        // Formun temiz (filtresiz) URL'ini çözüp tabloyu yeniden yüklüyoruz
        await loadTable(resolveUrl(form));
    }
});