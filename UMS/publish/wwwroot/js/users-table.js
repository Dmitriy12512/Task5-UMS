document.addEventListener("DOMContentLoaded", () => {
    const selectAll = document.getElementById("selectAll");
    const rowCheckboxes = Array.from(document.querySelectorAll(".js-row-checkbox"));
    const selectionButtons = Array.from(document.querySelectorAll(".js-requires-selection"));

    function updateToolbarAndHeader() {
        const checkedCount = rowCheckboxes.filter(cb => cb.checked).length;
        const total = rowCheckboxes.length;

        selectionButtons.forEach(btn => {
            btn.disabled = checkedCount === 0;
        });

        if (selectAll) {
            selectAll.checked = total > 0 && checkedCount === total;
            selectAll.indeterminate = checkedCount > 0 && checkedCount < total;
        }
    }

    if (selectAll) {
        selectAll.addEventListener("change", () => {
            rowCheckboxes.forEach(cb => {
                cb.checked = selectAll.checked;
            });
            updateToolbarAndHeader();
        });
    }

    rowCheckboxes.forEach(cb => {
        cb.addEventListener("change", updateToolbarAndHeader);
    });

    document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(el => {
        new bootstrap.Tooltip(el);
    });

    updateToolbarAndHeader();
});