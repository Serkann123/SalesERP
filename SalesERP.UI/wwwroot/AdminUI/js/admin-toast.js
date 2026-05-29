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

        const isSuccess = type !== 'error';
        const color = isSuccess ? 'success' : 'danger';

        const isDark = document.documentElement.classList.contains('dark-theme');
        const closeBtnClass = isDark ? 'btn-close btn-close-white' : 'btn-close';

        const toastEl = document.createElement('div');
        toastEl.className = `toast admin-custom-toast admin-custom-toast--${color} border-0`;
        toastEl.setAttribute('role', 'alert');

        toastEl.innerHTML = `
            <div class="toast-header border-0 pt-2 px-3 pb-1">
                <i class="bi-${isSuccess ? 'check' : 'x'}-circle-fill text-${color} fs-6 me-2"></i>
                <strong class="me-auto small text-${color}">${isSuccess ? 'İşlem Başarılı' : 'İşlem Başarısız'}</strong>
                <button type="button" class="${closeBtnClass}" data-bs-dismiss="toast"></button>
            </div>
            <div class="toast-body px-3 pb-2 pt-0 small"></div>
        `;

        toastEl.querySelector('.toast-body').textContent = message;
        getContainer().appendChild(toastEl);

        toastEl.addEventListener('hidden.bs.toast', () => toastEl.remove());

        // Bootstrap 5.2+ için otomatik kapatmayı kapatıp kontrolü tamamen JS'e devrediyoruz
        const instance = bootstrap.Toast.getOrCreateInstance(toastEl, {
            autohide: false
        });
        instance.show();

        // Fare odaklansa da, tıklansa da 3 saniye sonra animasyonla kapatır
        setTimeout(() => {
            if (document.body.contains(toastEl)) {
                instance.hide();
            }
        }, 3000);
    };
})();
