(function () {
    function initNumericLimits(root) {
        root.querySelectorAll?.('input[type="number"]:not([min])').forEach(input => {
            const name = (input.name || input.id || '').toLowerCase();
            input.min = /quantity|number|stock/.test(name) ? '1'
                : /amount|price|tax|total/.test(name) ? '0.01'
                : '0';
        });
    }

    function makeImagePlaceholder(image) {
        if (!image?.parentElement || image.dataset.fallbackApplied === 'true') return;
        image.dataset.fallbackApplied = 'true';
        const placeholder = document.createElement('div');
        placeholder.className = image.dataset.fallbackClass || 'product-image-empty';
        if (image.getAttribute('style')) placeholder.setAttribute('style', image.getAttribute('style'));
        placeholder.innerHTML = image.dataset.fallbackClass?.includes('product-detail-empty')
            ? '<i class="bi bi-image"></i><strong>Ürün görseli belirtilmemiş</strong>'
            : '<i class="bi bi-image"></i>';
        image.replaceWith(placeholder);
    }

    function initProductImages(root) {
        root.querySelectorAll?.('img[data-product-image]').forEach(image => {
            image.addEventListener('error', () => makeImagePlaceholder(image), { once: true });
            if (image.complete && image.naturalWidth === 0) makeImagePlaceholder(image);
        });
    }

    function initDescriptions(root) {
        root.querySelectorAll?.('.entity-table tbody tr').forEach(row => {
            if (row.dataset.descriptionReady === 'true') return;
            const headers = [...row.closest('table').querySelectorAll('thead th')];
            [...row.children].forEach((cell, index) => {
                if ((headers[index]?.textContent || '').trim().toLocaleLowerCase('tr-TR') !== 'açıklama') return;
                const value = (cell.dataset.description || cell.textContent || '').trim();
                if (!value || value === '-') return;
                row.dataset.descriptionReady = 'true';
                cell.dataset.description = value;
                cell.replaceChildren();
                const preview = document.createElement('span');
                preview.className = 'description-preview';
                preview.textContent = value;
                const panel = document.createElement('div');
                panel.className = 'description-inline-panel';
                const text = document.createElement('p');
                text.textContent = value;
                panel.appendChild(text);
                cell.append(preview, panel);

                requestAnimationFrame(() => {
                    const overflows = preview.scrollWidth > preview.clientWidth + 1;
                    cell.classList.toggle('description-cell', overflows);
                    if (!overflows) return;
                    const mark = document.createElement('span');
                    mark.className = 'description-overflow-mark';
                    mark.textContent = '…';
                    mark.setAttribute('aria-hidden', 'true');
                    cell.appendChild(mark);
                    cell.setAttribute('role', 'button');
                    cell.setAttribute('tabindex', '0');
                    cell.title = 'Açıklamayı genişletmek için tıklayın';
                });
            });
        });
    }

    function toggleDescription(cell) {
        const row = cell.closest('tr');
        const willOpen = !cell.classList.contains('is-expanded');
        row.closest('tbody')?.querySelectorAll('.description-cell.is-expanded').forEach(openCell => {
            if (openCell !== cell) {
                openCell.classList.remove('is-expanded');
            }
        });
        cell.classList.toggle('is-expanded', willOpen);
        cell.title = willOpen
            ? 'Açıklamayı daraltmak için tıklayın'
            : 'Açıklamayı genişletmek için tıklayın';
    }

    document.addEventListener('click', event => {
        const description = event.target.closest('.description-cell');
        if (description) {
            toggleDescription(description);
            return;
        }

        const searchTrigger = event.target.closest('[data-search-focus]');
        if (searchTrigger) {
            document.getElementById(searchTrigger.dataset.searchFocus)?.focus();
            return;
        }

        if (event.target.closest('[data-clear-cart]') && window.CatalogCart) {
            if ((CatalogCart.getItems?.() || []).length === 0) {
                window.showToast?.('Sepet boş', 'Sepette ürün bulunmuyor.', 'info');
                return;
            }
            CatalogCart.clear();
            window.CartPageHandler?.refresh();
            window.showToast?.('Sepet temizlendi', 'Tüm ürünler sepetten kaldırıldı.', 'success');
        }
    });

    document.addEventListener('keydown', event => {
        if ((event.key === 'Enter' || event.key === ' ') && event.target.matches('.description-cell')) {
            event.preventDefault();
            toggleDescription(event.target);
        }
    });

    function init(root = document) {
        initNumericLimits(root);
        initProductImages(root);
        initDescriptions(root);
    }

    document.addEventListener('DOMContentLoaded', () => init());
    new MutationObserver(mutations => mutations.forEach(mutation =>
        mutation.addedNodes.forEach(node => node.nodeType === 1 && init(node))))
        .observe(document.documentElement, { childList: true, subtree: true });
})();
