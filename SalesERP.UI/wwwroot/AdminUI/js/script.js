// Sidebar active link (Sol menü tıklama efekti için)
document.querySelectorAll(".sidebar-link").forEach((link) => {
    link.addEventListener("click", function () {
        if (this.style.color === "rgb(244, 63, 94)") return;

        document
            .querySelectorAll(".sidebar-link")
            .forEach((l) => l.classList.remove("active"));

        this.classList.add("active");
    });
});

// Sidebar Toggle
document.addEventListener("DOMContentLoaded", () => {
    const sidebarToggle = document.getElementById("sidebar-toggle");

    sidebarToggle.addEventListener("click", () => {
        document.body.classList.toggle("sidebar-collapsed");
    });
});


// Kullanıcı sayfasındaki rollerin detaylarını gösteren kutuyu kapatmak için yazılan script
document.addEventListener('click', function (e) {
    const allDetails = document.querySelectorAll('details.role-details');

    allDetails.forEach(details => {
        if (!details.contains(e.target)) {
            details.removeAttribute('open');
        }
    });
});


// Navbardaki kullanıcının menüsünü açıp kapatmak için yazılan script
function toggleUserDropdown(event) {
    event.stopPropagation();
    const dropdown = document.getElementById('userDropdown');
    const toggle = document.getElementById('userMenuToggle');

    dropdown.classList.toggle('show');
    toggle.classList.toggle('active');
}

window.addEventListener('click', function (e) {
    const dropdown = document.getElementById('userDropdown');
    const toggle = document.getElementById('userMenuToggle');

    if (dropdown && dropdown.classList.contains('show')) {
        if (!dropdown.contains(e.target) && !toggle.contains(e.target)) {
            dropdown.classList.remove('show');
            toggle.classList.remove('active');
        }
    }
});