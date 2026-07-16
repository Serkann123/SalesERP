const CatalogCart = (function () {
    const STORAGE_KEY = 'fieldsales-catalog-cart';
    const STATE_KEY = 'fieldsales-catalog-cart-state';

    let items = [];
    let isOpen = false;
    let eventHandlersBound = false;

    function load() {
        try {
            const stored = localStorage.getItem(STORAGE_KEY);
            const parsedItems = stored ? JSON.parse(stored) : [];
            items = Array.isArray(parsedItems) ? parsedItems : [];
        } catch (error) {
            items = [];
            // localStorage bozuk, temizle
            try {
                localStorage.removeItem(STORAGE_KEY);
            } catch {}
        }

        try {
            const state = localStorage.getItem(STATE_KEY);
            isOpen = state ? JSON.parse(state).isOpen === true : false;
        } catch (error) {
            isOpen = false;
            try {
                localStorage.removeItem(STATE_KEY);
            } catch {}
        }
    }

    function save() {
        try {
            localStorage.setItem(STORAGE_KEY, JSON.stringify(items));
            localStorage.setItem(STATE_KEY, JSON.stringify({ isOpen }));
        } catch {
        }
    }

    function getTotalQuantity() {
        return items.reduce((sum, item) => sum + item.quantity, 0);
    }

    function getTotalAmount() {
        return items.reduce((sum, item) => sum + item.price * item.quantity, 0);
    }

    function escapeHtml(text) {
        const div = document.createElement('div');
        div.textContent = text ?? '';
        return div.innerHTML;
    }

    function getOverlay() {
        let overlay = document.getElementById('catalogCartOverlay');
        if (!overlay) {
            overlay = document.createElement('div');
            overlay.id = 'catalogCartOverlay';
            overlay.className = 'catalog-cart-overlay';
            overlay.addEventListener('click', close);
            document.body.appendChild(overlay);
        }
        return overlay;
    }

    function setOverlay(visible) {
        const overlay = getOverlay();
        overlay.classList.toggle('is-active', visible);
    }

    function render() {
        const sidebar = document.getElementById('catalogCartSidebar');
        const toggle = document.getElementById('catalogCartToggle');
        const container = document.getElementById('catalogCartItems');
        const totalEl = document.getElementById('catalogCartTotalAmount');
        const badgeEl = document.getElementById('catalogCartToggleBadge');
        const headerCount = document.getElementById('catalogCartHeaderCount');

        if (!sidebar || !toggle || !container) return;

        const totalQty = getTotalQuantity();
        const hasItems = items.length > 0;

        if (!hasItems) {
            sidebar.classList.remove('is-open');
            sidebar.classList.add('is-hidden');
            toggle.classList.add('is-hidden');
            toggle.classList.remove('is-visible');
            setOverlay(false);
            isOpen = false;
            save();
            return;
        }

        sidebar.classList.remove('is-hidden');

        if (isOpen) {
            sidebar.classList.add('is-open');
            toggle.classList.remove('is-visible');
            toggle.classList.add('is-hidden');
            setOverlay(true);
        } else {
            sidebar.classList.remove('is-open');
            toggle.classList.remove('is-hidden');
            toggle.classList.add('is-visible');
            setOverlay(false);
        }

        if (badgeEl) badgeEl.textContent = totalQty;
        if (headerCount) headerCount.textContent = `${totalQty} ürün`;
        if (totalEl) totalEl.textContent = formatMoney(getTotalAmount());

        container.innerHTML = items.map(item => `
            <div class="catalog-cart-item">
                <img class="catalog-cart-item-img"
                     src="${escapeHtml(item.image)}"
                     alt="${escapeHtml(item.name)}">
                <div class="catalog-cart-item-body">
                    <div class="catalog-cart-item-name">${escapeHtml(item.name)}</div>
                    <div class="catalog-cart-item-unit">${formatMoney(item.price)} / adet</div>
                    <div class="catalog-cart-item-actions">
                        <div class="cart-qty">
                            <button type="button" class="cart-qty-btn" onclick="CatalogCart.updateQty(${item.id}, -1)" aria-label="Azalt">−</button>
                            <div class="cart-qty-value">${item.quantity}</div>
                            <button type="button" class="cart-qty-btn" onclick="CatalogCart.updateQty(${item.id}, 1)" aria-label="Artır">+</button>
                        </div>
                        <div class="catalog-cart-item-total">${formatMoney(item.price * item.quantity)}</div>
                    </div>
                </div>
            </div>
        `).join('');

        save();
    }

    function addItem(product) {
        const existing = items.find(x => x.id === product.id);

        if (existing) {
            const newQty = existing.quantity + product.quantity;
            const maxStock = existing.maxStock ?? product.maxStock;

            if (maxStock > 0 && newQty > maxStock) {
                existing.quantity = maxStock;
                if (typeof showToast === 'function') {
                    showToast('Stok sınırı', `En fazla ${maxStock} adet eklenebilir`, 'info');
                }
            } else {
                existing.quantity = newQty;
            }
        } else {
            items.push({
                id: product.id,
                name: product.name,
                price: product.price,
                quantity: product.quantity,
                image: product.image,
                maxStock: product.maxStock ?? 0
            });
        }

        isOpen = true;
        render();

        if (typeof showToast === 'function') {
            showToast('Sepete eklendi', `${product.name} (${product.quantity} adet)`, 'success');
        }
    }

    function updateQty(id, change) {
        const item = items.find(x => x.id === id);
        if (!item) return;

        const newQty = item.quantity + change;

        if (newQty <= 0) {
            removeItem(id);
            return;
        }

        if (item.maxStock > 0 && newQty > item.maxStock) {
            if (typeof showToast === 'function') {
                showToast('Stok sınırı', `En fazla ${item.maxStock} adet eklenebilir`, 'info');
            }
            return;
        }

        item.quantity = newQty;
        render();
    }

    function removeItem(id) {
        items = items.filter(x => x.id !== id);

        if (items.length === 0) {
            isOpen = false;
        }

        render();

        if (typeof showToast === 'function') {
            showToast('Ürün çıkarıldı', 'Sepet güncellendi', 'info');
        }
    }

    function open() {
        if (items.length === 0) return;
        isOpen = true;
        render();
    }

    function close() {
        isOpen = false;
        render();
    }

    function toggle() {
        if (items.length === 0) return;
        isOpen = !isOpen;
        render();
    }

    function init() {
        load();

        if (document.getElementById('catalogCartSidebar')) {
            isOpen = false;
        }

        render();

        if (eventHandlersBound) return;

        const toggleBtn = document.getElementById('catalogCartToggle');
        const closeBtn = document.getElementById('catalogCartClose');

        if (toggleBtn) {
            toggleBtn.addEventListener('click', open);
        }

        if (closeBtn) {
            closeBtn.addEventListener('click', close);
        }

        // Escape tuşu ile kapat
        document.addEventListener('keydown', function (event) {
            if (event.key === 'Escape' && isOpen) {
                close();
            }
        });

        eventHandlersBound = true;
    }

    return {
        init,
        addItem,
        updateQty,
        removeItem,
        open,
        close,
        toggle,
        getItems: () => [...items],
        getTotalQuantity,
        getTotalAmount
    };
})();

function addProductToCartFromModal() {
    const dataEl = document.getElementById('modalCartData');
    const qtyEl = document.getElementById('modalQuantityInput');

    if (!dataEl || !qtyEl) return;

    const quantity = parseInt(qtyEl.value, 10);
    if (isNaN(quantity) || quantity < 1) return;

    const maxStock = parseInt(dataEl.dataset.maxStock, 10) || 0;
    if (maxStock <= 0) return;

    CatalogCart.addItem({
        id: parseInt(dataEl.dataset.productId, 10),
        name: dataEl.dataset.productName,
        price: parseFloat(String(dataEl.dataset.productPrice).replace(',', '.')),
        quantity: quantity,
        image: dataEl.dataset.productImage,
        maxStock: maxStock
    });

    if (typeof closeProductDetail === 'function') {
        closeProductDetail(null);
    }
}


// Sepet Sayfası Yönetici Modülü
const CartPageHandler = (function () {
    function renderPageCart() {
        const container = document.getElementById('cartItems');
        const summaryCount = document.getElementById('summaryCount');
        const summaryTotal = document.getElementById('summaryTotal');
        const sendOrderButton = document.getElementById('sendOrderButton');

        if (!container) return; // Eğer sepet sayfasında değilsek çalışmasın

        // Katalog sepetinden güncel verileri çekiyoruz
        const items = CatalogCart.getItems();

        if (items.length === 0) {
            container.innerHTML = `
                <div id="emptyCartMessage" class="text-center py-5 text-secondary">
                    <div class="fw-bold fs-5 mb-1 text-dark">Sepetiniz boş</div>
                    <div class="cart-empty-description">Ürün kataloğuna dönerek sepete ürün ekleyebilirsiniz.</div>
                </div>`;
            if (summaryCount) summaryCount.textContent = "0";
            if (summaryTotal) summaryTotal.textContent = "₺0,00";
            if (sendOrderButton) sendOrderButton.disabled = true;
            return;
        }

        // HTML injection engellemek için basit escape fonksiyonu
        const escapeHtml = text => {
            const div = document.createElement('div');
            div.textContent = text ?? '';
            return div.innerHTML;
        };

        // Ürün listesini oluşturuyoruz
        container.innerHTML = items.map(item => `
            <div class="d-flex align-items-center justify-content-between border-bottom pb-3 gap-3">
                <div class="d-flex align-items-center gap-3">
                    <img src="${escapeHtml(item.image)}" alt="${escapeHtml(item.name)}" class="rounded-3 object-fit-cover" style="width: 70px; height: 70px; min-width: 70px;" />
                    <div>
                        <h5 class="mb-1 fs-6 fw-bold text-dark">${escapeHtml(item.name)}</h5>
                        <small class="text-muted">${formatMoney(item.price)} / adet</small>
                    </div>
                </div>
                <div class="d-flex align-items-center gap-4">
                    <div class="cart-qty d-flex align-items-center border rounded-3 bg-light">
                        <button type="button" class="btn btn-sm px-2 py-1 border-0" onclick="CartPageHandler.updateQuantity(${item.id}, -1)">−</button>
                        <div class="px-2 fw-bold font-monospace" style="min-width: 25px; text-align: center;">${item.quantity}</div>
                        <button type="button" class="btn btn-sm px-2 py-1 border-0" onclick="CartPageHandler.updateQuantity(${item.id}, 1)">+</button>
                    </div>
                    <div class="text-end" style="min-width: 100px;">
                        <strong class="font-monospace text-dark">${formatMoney(item.price * item.quantity)}</strong>
                    </div>
                </div>
            </div>
        `).join('');

        // Özet alanlarını güncelliyoruz
        if (summaryCount) summaryCount.textContent = CatalogCart.getTotalQuantity();
        if (summaryTotal) summaryTotal.textContent = formatMoney(CatalogCart.getTotalAmount());
        if (sendOrderButton) sendOrderButton.disabled = false;
    }

    function updateQuantity(id, change) {
        // Mevcut CatalogCart modülünün miktar değiştirme metodunu çağırıyoruz
        CatalogCart.updateQty(id, change);
        // Sayfayı yeniden çiziyoruz
        renderPageCart();
    }

    function init() {
        renderPageCart();
    }

    return {
        init: init,
        updateQuantity: updateQuantity,
        refresh: renderPageCart
    };
})();

function initializeFieldSalesCart() {
    CatalogCart.init();

    if (document.getElementById("cartPage")) {
        CartPageHandler.init();
    }
}

if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", initializeFieldSalesCart, { once: true });
} else {
    initializeFieldSalesCart();
}
