// Para birimi formatlama
function formatMoney(value) {
    return value.toLocaleString("tr-TR", {
        style: "currency",
        currency: "TRY"
    });
}

// Global Toast Bildirim Sistemi
function showToast(title, subtitle, type = 'success') {
    const container = document.getElementById('toastContainer');
    if (!container) return;

    const toast = document.createElement('div');
    toast.className = 'toast';

    const iconSvg = type === 'success'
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
        toast.classList.add('hiding');
        setTimeout(() => toast.remove(), 320);
    }, 2800);
}

// Customer Table görünümüne tıklanıldığında customer verilerini fetch ile çekme ve tabloya ekleme
// Görünüm Değiştirme Mekanizması ve

let isTableLoaded = false;

function toggleLayoutView(viewMode) {
    const grid = document.getElementById('cardGrid');
    const table = document.getElementById('tableWrap');
    const btnG = document.getElementById('viewGrid');
    const btnL = document.getElementById('viewList');

    if (!grid || !table) return;

    if (viewMode === 'list') {
        // 1. EĞER TABLO DAHA ÖNCE YÜKLENMEDİYSE SUNUCUDAN FETCH ET
        if (!isTableLoaded) {
            table.innerHTML = '<div class="text-center p-5 text-secondary"><div class="spinner-border spinner-border-sm me-2" role="status"></div>Yükleniyor...</div>';

            fetch("/FieldSales/Customer/GetCustomTable")
                .then(response => {
                    if (!response.ok) throw new Error("Veri çekilirken hata oluştu"); // 'id' hatası 'if' yapıldı
                    return response.text();
                })
                .then(html => {
                    table.innerHTML = html;
                    isTableLoaded = true;
                })
                .catch(err => {
                    console.error(err);
                    table.innerHTML = '<div class="text-center text-danger p-5">Müşteri verileri yüklenirken bir hata oluştu!</div>';
                });
        }

        // GÖRÜNÜRLÜK AYARLARI (Liste Modu: Grid gizle, Tablo göster)
        grid.classList.add('d-none');
        table.classList.remove('d-none');

        if (btnG && btnL) {
            btnG.classList.remove('active');
            btnL.classList.add('active');
        }
    } else if (viewMode === 'grid') {
        // Grid Modu: Tablo gizle, Grid göster
        grid.classList.remove('d-none');
        table.classList.add('d-none');

        if (btnG && btnL) {
            btnG.classList.add('active');
            btnL.classList.remove('active');
        }
    }
}
// Global Filtre Temizleme Fonksiyonu
function clearFilters() {
    const searchInput = document.getElementById("searchInput");
    const categoryFilter = document.getElementById("categoryFilter");
    const cityFilter = document.getElementById("cityFilter");
    const districtFilter = document.getElementById("districtFilter");
    const filterForm = document.getElementById("filterForm");

    if (searchInput) searchInput.value = "";
    if (categoryFilter) categoryFilter.value = "";
    if (cityFilter) cityFilter.value = "";
    if (districtFilter) districtFilter.innerHTML = '<option value="">Tüm ilçeler</option>';

    if (filterForm) {
        filterForm.submit();
    }
}

// Field Sales Cart Özet Bilgilerini Güncelleme
document.addEventListener('DOMContentLoaded', function () {
    if (typeof CatalogCart === 'undefined') {
        return;
    }

    CatalogCart.init();

    const cartItems = CatalogCart.getItems();
    const summaryCount = document.getElementById('summaryCount');
    const summaryTotal = document.getElementById('summaryTotal');
    const sendOrderButton = document.getElementById('sendOrderButton');

    if (summaryCount) {
        summaryCount.textContent = CatalogCart.getTotalQuantity();
    }

    if (summaryTotal) {
        summaryTotal.textContent = formatMoney(
            CatalogCart.getTotalAmount()
        );
    }

    if (sendOrderButton) {
        sendOrderButton.disabled = cartItems.length === 0;
    }
});