(function () {
    var STORAGE_KEY = 'fieldsales-dark-theme';

    function applyTheme(isDark) {
        document.body.classList.toggle('dark-theme', isDark);
        var toggle = document.getElementById('themeToggle');
        if (toggle) {
            toggle.checked = isDark;
        }
    }

    function initTheme() {
        var isDark = false;
        try {
            isDark = localStorage.getItem(STORAGE_KEY) === 'true';
        } catch (e) { }

        applyTheme(isDark);

        var toggle = document.getElementById('themeToggle');
        if (!toggle || toggle.dataset.themeBound === 'true') {
            return;
        }

        toggle.dataset.themeBound = 'true';
        toggle.addEventListener('change', function () {
            var dark = toggle.checked;
            applyTheme(dark);
            try {
                localStorage.setItem(STORAGE_KEY, dark ? 'true' : 'false');
            } catch (e) { }
        });
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initTheme);
    } else {
        initTheme();
    }
})();
