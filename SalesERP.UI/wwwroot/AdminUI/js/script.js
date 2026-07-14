// =====================================================
// SIDEBAR AKTİF MENÜ
// =====================================================

document.querySelectorAll(".sidebar-link").forEach((link) => {
    link.addEventListener("click", function () {
        document.querySelectorAll(".sidebar-link").forEach((item) => {
            item.classList.remove("active");
        });

        this.classList.add("active");

        // Mobilde menü seçildikten sonra sidebar'ı kapat
        if (window.matchMedia("(max-width: 768px)").matches) {
            document.body.classList.remove("sidebar-collapsed");
        }
    });
});


// =====================================================
// SIDEBAR AÇMA / KAPATMA
// =====================================================

document.addEventListener("DOMContentLoaded", () => {
    const sidebarToggle = document.getElementById("sidebar-toggle");
    const sidebar = document.querySelector(".admin-sidebar");
    const storageKey = "admin-sidebar-collapsed";
    const desktopMedia = window.matchMedia("(min-width: 769px)");

    if (!sidebarToggle || !sidebar) {
        return;
    }

    function isDesktop() {
        return desktopMedia.matches;
    }

    function openSidebar() {
        document.body.classList.add("sidebar-collapsed");
        sidebarToggle.setAttribute("aria-expanded", "true");
    }

    function closeSidebar() {
        document.body.classList.remove("sidebar-collapsed");
        sidebarToggle.setAttribute("aria-expanded", "false");
    }

    function toggleSidebar() {
        const isOpen = document.body.classList.toggle(
            "sidebar-collapsed"
        );

        sidebarToggle.setAttribute(
            "aria-expanded",
            isOpen.toString()
        );

        // Masaüstündeki sidebar tercihini sakla
        if (isDesktop()) {
            localStorage.setItem(
                storageKey,
                isOpen ? "1" : "0"
            );
        }
    }

    // İlk açılış
    if (isDesktop()) {
        const sidebarCollapsed =
            localStorage.getItem(storageKey) === "1";

        document.body.classList.toggle(
            "sidebar-collapsed",
            sidebarCollapsed
        );

        sidebarToggle.setAttribute(
            "aria-expanded",
            (!sidebarCollapsed).toString()
        );
    } else {
        closeSidebar();
    }

    sidebarToggle.addEventListener("click", (event) => {
        event.stopPropagation();
        toggleSidebar();
    });

    // Mobilde sidebar dışına tıklanınca kapat
    document.addEventListener("click", (event) => {
        if (isDesktop()) {
            return;
        }

        const sidebarIsOpen =
            document.body.classList.contains(
                "sidebar-collapsed"
            );

        if (
            sidebarIsOpen &&
            !sidebar.contains(event.target) &&
            !sidebarToggle.contains(event.target)
        ) {
            closeSidebar();
        }
    });

    // Escape tuşuyla mobil sidebar'ı kapat
    document.addEventListener("keydown", (event) => {
        if (
            event.key === "Escape" &&
            !isDesktop() &&
            document.body.classList.contains(
                "sidebar-collapsed"
            )
        ) {
            closeSidebar();
            sidebarToggle.focus();
        }
    });

    // Ekran boyutu değiştiğinde sidebar durumunu düzenle
    desktopMedia.addEventListener("change", (event) => {
        if (event.matches) {
            const sidebarCollapsed =
                localStorage.getItem(storageKey) === "1";

            document.body.classList.toggle(
                "sidebar-collapsed",
                sidebarCollapsed
            );

            sidebarToggle.setAttribute(
                "aria-expanded",
                (!sidebarCollapsed).toString()
            );
        } else {
            closeSidebar();
        }
    });
});


// =====================================================
// KULLANICI ROL DETAYLARI
// =====================================================

document.addEventListener("click", (event) => {
    const roleDetails =
        document.querySelectorAll("details.role-details");

    roleDetails.forEach((details) => {
        if (!details.contains(event.target)) {
            details.removeAttribute("open");
        }
    });
});


// =====================================================
// NAVBAR KULLANICI MENÜSÜ
// =====================================================

function toggleUserDropdown(event) {
    event.stopPropagation();

    const dropdown =
        document.getElementById("userDropdown");

    const toggle =
        document.getElementById("userMenuToggle");

    if (!dropdown || !toggle) {
        return;
    }

    const isOpen = dropdown.classList.toggle("show");

    toggle.classList.toggle("active", isOpen);
    toggle.setAttribute(
        "aria-expanded",
        isOpen.toString()
    );
}


// Kullanıcı menüsünün dışına tıklanınca kapat
window.addEventListener("click", (event) => {
    const dropdown =
        document.getElementById("userDropdown");

    const toggle =
        document.getElementById("userMenuToggle");

    if (!dropdown || !toggle) {
        return;
    }

    if (
        dropdown.classList.contains("show") &&
        !dropdown.contains(event.target) &&
        !toggle.contains(event.target)
    ) {
        closeUserDropdown(dropdown, toggle);
    }
});



function closeUserDropdown(dropdown, toggle) {
    dropdown.classList.remove("show");
    toggle.classList.remove("active");
    toggle.setAttribute("aria-expanded", "false");
}