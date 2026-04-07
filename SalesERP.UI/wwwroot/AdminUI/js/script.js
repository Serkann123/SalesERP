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
