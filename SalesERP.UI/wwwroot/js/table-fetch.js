document.addEventListener("click", async function (e) {

    const link = e.target.closest(".custom-pagination a");
    if (!link) return;

    e.preventDefault();

    await loadTable(link.href);
});

async function loadTable(url) {

    const response = await fetch(url, {
        headers: {
            "X-Requested-With": "XMLHttpRequest"
        }
    });

    const html = await response.text();

    document.getElementById("tableAjaxContent").innerHTML = html;
}
