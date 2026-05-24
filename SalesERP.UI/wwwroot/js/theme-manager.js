// Sayfa açıldığında kayıtlı temayı uygular.
// Butona tıklandığında temayı değiştirir ve tercihi localStorage'da saklar.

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

    function applyTheme(isDark) {
        document.documentElement.classList.toggle('dark-theme', isDark);
        var toggle = document.getElementById('themeToggle');
        if (toggle) {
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

    // Sayfa açılır açılmaz localStorage'a bakıyoruz; dark theme aktifse
    // <html> etiketine dark-theme class'ını hemen ekliyoruz.
    // Böylece kullanıcı sayfayı her açtığında tercih ettiği tema otomatik uygulanır.
    // Bu script her iki panel için de otomatik çalışır.
    function initTheme() {
        if (readTheme()) {
            document.documentElement.classList.add('dark-theme');
        }

        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', function () {
                applyTheme(readTheme());
                bindToggle();
            });
        } else {
            applyTheme(readTheme());
            bindToggle();
        }
    }

    initTheme();
})();