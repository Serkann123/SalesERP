(function () {
    // ----------------------------------------------------------------
    // Yardimci: HTML encode
    // ----------------------------------------------------------------
    function escapeHtml(value) {
        if (typeof FieldSalesAutocomplete !== 'undefined') {
            return FieldSalesAutocomplete.escapeHtml(value);
        }
        const div = document.createElement('div');
        div.textContent = value ?? '';
        return div.innerHTML;
    }

    // ----------------------------------------------------------------
    // Urun detay modali ac
    // ----------------------------------------------------------------
    window.openProductDetail = async function (productId) {
        const id = Number(productId);
        const container = document.getElementById('productDetailModalContainer');

        if (!Number.isInteger(id) || id <= 0 || !container) return;

        try {
            const response = await fetch('/FieldSales/Catalog/DetailModal?id=' + id);

            if (!response.ok) {
                throw new Error('HTTP ' + response.status);
            }

            container.innerHTML = await response.text();
        } catch (err) {
            if (typeof showToast === 'function') {
                showToast('Hata', 'Urun detayi yuklenemedi.', 'error');
            }
        }
    };

    // ----------------------------------------------------------------
    // Urun detay modali kapat
    // ----------------------------------------------------------------
    window.closeProductDetail = function () {
        const container = document.getElementById('productDetailModalContainer');

        if (container) {
            container.innerHTML = '';
        }
    };

    // ----------------------------------------------------------------
    // Modal icinde fiyat guncelle
    // ----------------------------------------------------------------
    window.updateModalTotalPrice = function () {
        const priceEl    = document.getElementById('modalTotalPrice');
        const quantityEl = document.getElementById('modalQuantityInput');

        if (!priceEl || !quantityEl) return;

        const unitPrice = Number(String(priceEl.dataset.unitPrice).replace(',', '.'));
        const maximum   = Number(quantityEl.max);
        let   quantity  = Number.parseInt(quantityEl.value, 10);

        if (!Number.isFinite(unitPrice)) return;

        if (!Number.isInteger(quantity) || quantity < 1) {
            quantity = 1;
        }

        if (Number.isInteger(maximum) && maximum > 0 && quantity > maximum) {
            quantity = maximum;
        }

        quantityEl.value  = quantity;
        priceEl.textContent = formatMoney(unitPrice * quantity);
    };

    // ----------------------------------------------------------------
    // Sayfa hazir oldugunda calis
    // ----------------------------------------------------------------
    $(function () {
        // Urun karti event delegation (click + klavye)
        document.addEventListener('click', function (event) {
            const trigger = event.target.closest('.js-product-detail');

            if (trigger) {
                window.openProductDetail(trigger.dataset.productId);
            }
        });

        document.addEventListener('keydown', function (event) {
            if (event.key !== 'Enter' && event.key !== ' ') return;

            const trigger = event.target.closest('.js-product-detail');

            if (trigger) {
                event.preventDefault();
                window.openProductDetail(trigger.dataset.productId);
            }
        });

        // Katalog autocomplete
        if (typeof FieldSalesAutocomplete === 'undefined') return;

        FieldSalesAutocomplete.init({
            selector: '#searchInput',
            url: '/FieldSales/Catalog/AutocompleteSearch',

            formatTemplate: function (suggestion, value) {
                const price = suggestion.data.price !== undefined
                    ? escapeHtml(suggestion.data.price + ' TL')
                    : '';

                return '<div class="autocomplete-product-container">'
                     +   '<div class="autocomplete-title">' + escapeHtml(value) + '</div>'
                     +   '<div class="autocomplete-price-wrapper">'
                     +     '<span class="badge bg-success-subtle text-success fw-bold autocomplete-product-badge">' + price + '</span>'
                     +   '</div>'
                     + '</div>';
            },

            onSelect: function () {
                var form = document.getElementById('filterForm');

                if (form) {
                    form.requestSubmit();
                }
            }
        });
    });
})();
