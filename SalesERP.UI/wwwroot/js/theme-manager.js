// Kayıtlı temayı uygular; toggle ile değiştirir (localStorage: saleserp-dark-theme).
// Erken class uygulaması _ThemeInit.cshtml içinde; bu dosya senkronizasyon ve olayları yönetir.

(function () {
    var STORAGE_KEY = 'saleserp-dark-theme';

    function readTheme() {
        try {
            return localStorage.getItem(STORAGE_KEY) === 'true';
        } catch (e) { }
        return false;
    }

    function writeTheme(isDark) {
        try {
            localStorage.setItem(STORAGE_KEY, isDark ? 'true' : 'false');
        } catch (e) { }
    }

    function syncAuthBody(isDark) {
        if (!document.body || !document.body.classList.contains('auth-page')) {
            return;
        }
        document.body.classList.toggle('dark-theme', isDark);
    }

    function applyTheme(isDark) {
        document.documentElement.classList.toggle('dark-theme', isDark);
        syncAuthBody(isDark);

        var toggle = document.getElementById('themeToggle');
        if (toggle && toggle.checked !== isDark) {
            toggle.checked = isDark;
        }
    }

    function bindToggle() {
        var toggle = document.getElementById('themeToggle');
        if (!toggle || toggle.dataset.themeBound === 'true') {
            return;
        }
        toggle.dataset.themeBound = 'true';
        toggle.addEventListener('change', function () {
            var dark = toggle.checked;
            applyTheme(dark);
            writeTheme(dark);
        });
    }

    function finishInit() {
        applyTheme(readTheme());
        document.documentElement.classList.remove('theme-init-pending');
    }

    function initTheme() {
        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', function () {
                finishInit();
                bindToggle();
            });
        } else {
            finishInit();
            bindToggle();
        }
    }

    initTheme();
})();
