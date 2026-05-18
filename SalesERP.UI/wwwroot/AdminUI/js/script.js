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

//Mobil Görünümde sidebar açma / kapatma yapan buton
document.addEventListener("DOMContentLoaded", () => {

    const sidebarToggle = document.getElementById("sidebar-toggle");
    const sidebar = document.querySelector(".admin-sidebar");

    sidebarToggle.addEventListener("click", () => {
        sidebar.classList.toggle("admin-sidebar-open");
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