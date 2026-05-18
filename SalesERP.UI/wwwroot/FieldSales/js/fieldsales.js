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

// Müşteri Seç sayfasındaki görünüm değiştirme mekanizması (DOM Manipülasyonu)
function toggleLayoutView(viewMode) {
    const grid = document.getElementById('cardGrid');
    const table = document.getElementById('tableWrap');
    const btnG = document.getElementById('viewGrid');
    const btnL = document.getElementById('viewList');

    if (!grid || !table) return;

    if (viewMode === 'grid') {
        grid.style.display = '';
        table.style.display = 'none';
        btnG.classList.add('active');
        btnL.classList.remove('active');
    } else {
        grid.style.display = 'none';
        table.style.display = 'block';
        btnG.classList.remove('active');
        btnL.classList.add('active');
    }
}