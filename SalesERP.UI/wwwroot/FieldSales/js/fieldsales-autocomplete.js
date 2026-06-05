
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
                    // Aranan kelimeyi kalınlaştırma (Highlight)
                    let pattern = '(' + currentValue.replace(/[|\\{}()[\]^$+*?.]/g, '\\$&') + ')';
                    let highlightedValue = suggestion.value.replace(new RegExp(pattern, 'gi'), '<strong>$1</strong>');

                    // Sadece dışarıdan geçilen özel şablon fonksiyonunu tetikler
                    if (typeof config.formatTemplate === 'function') {
                        return config.formatTemplate(suggestion, highlightedValue);
                    }

                    return suggestion.value; // Fallback olarak düz text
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