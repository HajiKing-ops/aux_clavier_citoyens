document.addEventListener("submit", (event) => {
    const confirmation = event.target.dataset.confirm;
    if (confirmation && !window.confirm(confirmation)) {
        event.preventDefault();
    }
});

const matchForm = document.querySelector("[data-match-form]");
if (matchForm) {
    const rows = matchForm.querySelector("[data-match-rows]");
    const template = rows.firstElementChild.cloneNode(true);
    const addButton = matchForm.querySelector("[data-add-match]");

    function renumberRows() {
        const matchRows = rows.querySelectorAll("[data-match-row]");
        matchRows.forEach((row, index) => {
            row.querySelector("legend").textContent = "Match à programmer " + (index + 1);
            row.querySelectorAll("[data-field]").forEach((input) => {
                input.name = "lignes[" + index + "]." + input.dataset.field;
            });
            row.querySelector("[data-remove-match]").hidden = matchRows.length === 1;
        });
    }

    addButton.hidden = false;
    addButton.addEventListener("click", () => {
        const row = template.cloneNode(true);
        rows.append(row);
        renumberRows();
        row.querySelector("input").focus();
    });

    rows.addEventListener("click", (event) => {
        if (event.target.matches("[data-remove-match]")) {
            event.target.closest("[data-match-row]").remove();
            renumberRows();
            addButton.focus();
        }
    });
    renumberRows();
}
