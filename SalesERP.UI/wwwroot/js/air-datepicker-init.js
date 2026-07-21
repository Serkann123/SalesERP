(function () {
    const trLocale = {
        days: ['Pazar', 'Pazartesi', 'Salı', 'Çarşamba', 'Perşembe', 'Cuma', 'Cumartesi'],
        daysShort: ['Paz', 'Pzt', 'Sal', 'Çar', 'Per', 'Cum', 'Cmt'],
        daysMin: ['PZ', 'PT', 'SA', 'ÇA', 'PE', 'CU', 'CT'],
        months: ['Ocak', 'Şubat', 'Mart', 'Nisan', 'Mayıs', 'Haziran', 'Temmuz', 'Ağustos', 'Eylül', 'Ekim', 'Kasım', 'Aralık'],
        monthsShort: ['Oca', 'Şub', 'Mar', 'Nis', 'May', 'Haz', 'Tem', 'Ağu', 'Eyl', 'Eki', 'Kas', 'Ara'],
        today: 'Bugün',
        clear: 'Temizle',
        dateFormat: 'dd.MM.yyyy',
        firstDay: 1
    };

    function toIso(date) {
        if (!(date instanceof Date) || Number.isNaN(date.getTime())) return '';
        const year = date.getFullYear();
        const month = String(date.getMonth() + 1).padStart(2, '0');
        const day = String(date.getDate()).padStart(2, '0');
        return `${year}-${month}-${day}`;
    }

    function initDatepicker(input) {
        if (!input || input.dataset.airDatepickerReady === 'true' || typeof AirDatepicker === 'undefined') return;

        const originalName = input.getAttribute('name');
        const initialValue = input.value;
        const hidden = document.createElement('input');
        hidden.type = 'hidden';
        hidden.value = initialValue;
        if (originalName) hidden.name = originalName;
        input.insertAdjacentElement('afterend', hidden);

        input.removeAttribute('name');
        input.removeAttribute('onclick');
        input.type = 'text';
        input.readOnly = true;
        input.placeholder = 'Tarih seçiniz...';
        input.classList.add('air-date-input');
        input.dataset.airDatepickerReady = 'true';

        new AirDatepicker(input, {
            locale: trLocale,
            selectedDates: initialValue ? [initialValue] : [],
            dateFormat: 'dd.MM.yyyy',
            autoClose: true,
            position: 'bottom left',
            buttons: [
                {
                    content: 'Bugün',
                    className: 'air-datepicker-button',
                    onClick: function (datepicker) {
                        datepicker.selectDate(new Date(), { updateTime: false });
                        datepicker.hide();
                    }
                },
                'clear'
            ],
            onSelect: function ({ date }) {
                hidden.value = date ? toIso(date) : '';
                hidden.dispatchEvent(new Event('change', { bubbles: true }));
            }
        });
    }

    function initAll(root = document) {
        if (root.matches?.('input[type="date"]')) initDatepicker(root);
        root.querySelectorAll?.('input[type="date"]').forEach(initDatepicker);
    }

    document.addEventListener('DOMContentLoaded', () => initAll());
    new MutationObserver(mutations => mutations.forEach(mutation =>
        mutation.addedNodes.forEach(node => node.nodeType === 1 && initAll(node))))
        .observe(document.documentElement, { childList: true, subtree: true });
})();
