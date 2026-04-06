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

// Avatar dropdown toggle (Profil menüsünü açıp kapatmak için)
const avatarBtn = document.getElementById("avatarBtn");
const profileDropdown = document.getElementById("profileDropdown");

avatarBtn.addEventListener("click", function (e) {
    e.stopPropagation();
    profileDropdown.classList.toggle("open");
});

document.addEventListener("click", function (e) {
    if (!profileDropdown.contains(e.target)) {
        profileDropdown.classList.remove("open");
    }
});

// Theme toggle
const themeToggle = document.getElementById("themeToggle");
const themeMainIcon = document.getElementById("themeMainIcon");
const themeSideIcon = document.getElementById("themeSideIcon");

if (themeToggle && themeMainIcon && themeSideIcon) {
    const savedTheme = localStorage.getItem("admin-theme");

    if (savedTheme === "dark") {
        document.body.classList.add("dark-mode");
        themeToggle.classList.add("active");
        themeMainIcon.className = "bi bi-moon-stars";
        themeSideIcon.className = "bi bi-sun";
    }

    themeToggle.addEventListener("click", function () {
        themeToggle.classList.toggle("active");
        document.body.classList.toggle("dark-mode");

        if (themeToggle.classList.contains("active")) {
            themeMainIcon.className = "bi bi-moon-stars";
            themeSideIcon.className = "bi bi-sun";
            localStorage.setItem("admin-theme", "dark");
        } else {
            themeMainIcon.className = "bi bi-sun";
            themeSideIcon.className = "bi bi-moon-stars";
            localStorage.setItem("admin-theme", "light");
        }
    });
}