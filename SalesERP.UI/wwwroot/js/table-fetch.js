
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
    // 1. Arama kutusunu temizle
    const searchInput = document.getElementById("searchInput");
    if (searchInput) searchInput.value = "";

    const searchClearBtn = document.getElementById("searchClearBtn");
    if (searchClearBtn) searchClearBtn.classList.add("d-none");

    // 2. Formun içindeki tüm işaretli sütun checkbox'larını bul ve temizle
    document.querySelectorAll(".search-filter-container input[name='SearchFields']")
        .forEach(cb => cb.checked = false);

    // FIX: Sonsuz döngüyü engellemek için doğrudan saf fetch yapıldı (loadTable çağrılmadı)
    const response = await fetch(window.location.href, { headers: { "X-Requested-With": "XMLHttpRequest" } });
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