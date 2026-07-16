
async function loadTable(url) {
    const container = document.getElementById("tableAjaxContent");
    if (!url || !container) return;

    try {
        const response = await fetch(url, { 
            headers: { "X-Requested-With": "XMLHttpRequest" } 
        });
        
        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }

        const html = await response.text();
        container.innerHTML = html;
        history.pushState(null, '', url);
    } catch (error) {
        console.error('Tablo yüklenirken hata:', error);
        container.innerHTML = '<div class="alert alert-danger">Veriler yüklenirken bir hata oluştu.</div>';
    }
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

    try {
        const response = await fetch(window.location.href, {
            headers: {
                "X-Requested-With": "XMLHttpRequest"
            }
        });

        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }

        const container = document.getElementById("tableAjaxContent");
        if (container) {
            container.innerHTML = await response.text();
        }
    } catch (error) {
        console.error('Sayfa yüklenirken hata:', error);
        const container = document.getElementById("tableAjaxContent");
        if (container) {
            container.innerHTML = '<div class="alert alert-danger">Veriler yüklenirken bir hata oluştu.</div>';
        }
    }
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