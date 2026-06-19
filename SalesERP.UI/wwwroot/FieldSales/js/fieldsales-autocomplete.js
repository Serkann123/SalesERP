const FieldSalesAutocomplete = (function () {

    return {
        init: function (config) {
            const $input = $(config.selector);
            if ($input.length === 0) return;

            // Çift bağlanmayı önlemek için eski instance'ı temizle
            if ($input.data('autocomplete')) {
                $input.autocomplete('dispose');
            }

            $input.autocomplete({
                serviceUrl: config.url,
                paramName: 'query',
                minChars: 1,
                deferRequestBy: 200,
                noCache: false,

                formatResult: function (suggestion, currentValue) {
                    let displayValue = suggestion.value;

                    // Highlight (mavi/kalın gösterme) tamamen kaldırıldı

                    if (typeof config.formatTemplate === 'function') {
                        return config.formatTemplate(suggestion, displayValue);
                    }

                    return displayValue;
                },

                onSelect: function (suggestion) {
                    if (typeof config.onSelect === 'function') {
                        config.onSelect(suggestion);
                    }
                }
            });
        }
    };

})();