(function () {
    // ----------------------------------------------------------------
    // Sehir / ilce filtre baslatma
    // ----------------------------------------------------------------
    function initLocationFilters() {
        var form           = document.getElementById('filterForm');
        var cityFilter     = document.getElementById('cityFilter');
        var districtFilter = document.getElementById('districtFilter');

        if (!form || !cityFilter || !districtFilter) return;
        if (typeof initCityDistrict !== 'function') return;

        initCityDistrict(
            '#cityFilter',
            '#districtFilter',
            form.dataset.citiesUrl,
            form.dataset.selectedCity    || '',
            form.dataset.selectedDistrict || ''
        );
    }

    // ----------------------------------------------------------------
    // Sayfa hazir oldugunda calis
    // ----------------------------------------------------------------
    $(function () {
        initLocationFilters();

        if (typeof FieldSalesAutocomplete === 'undefined') return;

        var escapeHtml = FieldSalesAutocomplete.escapeHtml;

        FieldSalesAutocomplete.init({
            selector: '#searchInput',
            url: '/FieldSales/Customer/AutocompleteSearch',

            formatTemplate: function (suggestion, value) {
                var phone    = escapeHtml(suggestion.data.phone    || '');
                var city     = escapeHtml(suggestion.data.city     || '');
                var district = escapeHtml(suggestion.data.district || '');

                return '<div class="autocomplete-item-content">'
                     +   '<div class="autocomplete-title">' + escapeHtml(value) + '</div>'
                     +   '<div class="autocomplete-meta">'
                     +     '<span class="autocomplete-phone">'    + phone    + '</span>'
                     +     '<span class="autocomplete-divider">&bull;</span>'
                     +     '<span class="autocomplete-location">' + city + ' / ' + district + '</span>'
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
