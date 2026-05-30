(function () {
    const getContainer = () => {
        let c = document.getElementById('adminToastContainer');
        if (!c) {
            c = document.createElement('div');
            c.id = 'adminToastContainer';
            c.className = 'toast-container position-fixed bottom-0 end-0 p-2';
            c.style.zIndex = '1090';
            document.body.appendChild(c);
        }
        return c;
    };

    window.showAdminToast = function (message, type) {
        if (!message || typeof bootstrap === 'undefined') return;

        // 1. HTML'deki template elementini bul
        const template = document.getElementById('adminToastTemplate');
        if (!template) return;

        // 2. Şablonun bir kopyasını (clone) oluştur
        const toastClone = template.content.cloneNode(true);
        const toastEl = toastClone.querySelector('.toast'); // Gerçek div elementini al

        // Durum kontrolleri
        const isSuccess = type !== 'error';
        const color = isSuccess ? 'success' : 'danger';
        const isDark = document.documentElement.classList.contains('dark-theme');

        // 3. Elemanları şablon üzerinden seçip dinamik değerleri ata
        toastEl.classList.add(`admin-custom-toast--${color}`);

        // İkon ve Başlık
        const iconEl = toastEl.querySelector('.toast-icon');
        iconEl.classList.add(isSuccess ? 'bi-check-circle-fill' : 'bi-x-circle-fill', `text-${color}`);

        const titleEl = toastEl.querySelector('.toast-title');
        titleEl.classList.add(`text-${color}`);
        titleEl.textContent = isSuccess ? 'İşlem Başarılı' : 'İşlem Başarısız';

        // Kapatma butonu (Dark theme kontrolü)
        const closeBtn = toastEl.querySelector('.btn-close');
        if (isDark) {
            closeBtn.classList.add('btn-close-white');
        }

        // Mesaj içeriği
        toastEl.querySelector('.toast-body').textContent = message;

        // 4. Container'a ekle
        getContainer().appendChild(toastEl);

        // Bootstrap işlemleri ve otomatik silme
        toastEl.addEventListener('hidden.bs.toast', () => toastEl.remove());

        const instance = bootstrap.Toast.getOrCreateInstance(toastEl, {
            autohide: false
        });
        instance.show();

        setTimeout(() => {
            if (document.body.contains(toastEl)) {
                instance.hide();
            }
        }, 3000);
    };
})();