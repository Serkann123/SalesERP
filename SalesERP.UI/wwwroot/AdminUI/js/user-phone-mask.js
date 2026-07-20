document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('[data-phone-mask]').forEach(function (input) {
        input.addEventListener('input', function () {
            this.value = formatPhone(this.value);

            if (window.jQuery && jQuery(this).data('validator'))
                jQuery(this).valid();
        });

        if (input.value)
            input.value = formatPhone(input.value);
    });
});

function formatPhone(value) {
    let digits = value.replace(/\D/g, '');

    if (digits.startsWith('90') && digits.length > 10)
        digits = digits.substring(2);

    if (digits === '0')
        return '0';

    if (digits.startsWith('0'))
        digits = digits.substring(1);

    digits = digits.substring(0, 10);

    if (digits.length === 0)
        return '';

    let result = '0 (' + digits.substring(0, 3);

    if (digits.length >= 3)
        result += ')';

    if (digits.length > 3)
        result += ' ' + digits.substring(3, 6);

    if (digits.length > 6)
        result += ' ' + digits.substring(6, 8);

    if (digits.length > 8)
        result += ' ' + digits.substring(8, 10);

    return result;
}