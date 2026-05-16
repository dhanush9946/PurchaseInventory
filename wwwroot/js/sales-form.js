let rowIndex = 1;

// =========================
// ADD NEW ROW
// =========================
document.getElementById("addRowBtn")?.addEventListener("click", function () {
    const tbody = document.getElementById("salesBody");
    const firstRow = tbody.querySelector("tr");
    const newRow = firstRow.cloneNode(true);

    // Clear inputs in new row
    newRow.querySelectorAll("input").forEach(input => {
        if (!input.classList.contains("tax-display") && !input.classList.contains("line-total")) {
            input.value = input.classList.contains("qty") ? "1" : "0";
        } else {
            input.value = "0.00";
        }
    });

    newRow.querySelectorAll("select").forEach(select => {
        select.value = "";
    });

    // Update names for model binding
    newRow.querySelectorAll("[name]").forEach(element => {
        const name = element.getAttribute("name");
        const newName = name.replace(/\[\d+\]/, `[${rowIndex}]`);
        element.setAttribute("name", newName);
        element.setAttribute("id", newName.replace(".", "_"));
    });

    tbody.appendChild(newRow);
    rowIndex++;
});

// =========================
// REMOVE ROW
// =========================
document.addEventListener("click", function (e) {
    if (e.target.classList.contains("remove-row")) {
        const tbody = document.getElementById("salesBody");
        if (tbody.querySelectorAll("tr").length > 1) {
            e.target.closest("tr").remove();
            recalcTotals();
        } else {
            alert("At least one item is required.");
        }
    }
});

// =========================
// AUTO CALCULATE
// =========================
document.addEventListener("input", function (e) {
    if (e.target.classList.contains("qty") || e.target.classList.contains("rate")) {
        recalcRow(e.target.closest("tr"));
    }
});

document.addEventListener("change", function (e) {
    if (e.target.classList.contains("product-select")) {
        recalcRow(e.target.closest("tr"));
    }
});

// =========================
// RECALCULATE SINGLE ROW
// =========================
function recalcRow(row) {
    const productSelect = row.querySelector(".product-select");
    const qty = parseFloat(row.querySelector(".qty").value) || 0;
    const rate = parseFloat(row.querySelector(".rate").value) || 0;

    const selectedOption = productSelect.options[productSelect.selectedIndex];
    const taxPercentage = parseFloat(selectedOption?.dataset?.tax) || 0;

    // Calculations
    const lineTotal = qty * rate;
    
    // Update UI
    row.querySelector(".tax-display").value = taxPercentage.toFixed(2);
    row.querySelector(".line-total").value = lineTotal.toFixed(2);

    recalcTotals();
}

// =========================
// RECALCULATE OVERALL TOTALS
// =========================
function recalcTotals() {
    let grandTotal = 0;
    let grandTax = 0;

    document.querySelectorAll("#salesBody tr").forEach(row => {
        const qty = parseFloat(row.querySelector(".qty").value) || 0;
        const rate = parseFloat(row.querySelector(".rate").value) || 0;
        const taxPercentage = parseFloat(row.querySelector(".tax-display").value) || 0;

        const lineTotal = qty * rate;
        const lineTax = (lineTotal * taxPercentage) / 100;

        grandTotal += lineTotal;
        grandTax += lineTax;
    });

    const netAmount = grandTotal + grandTax;

    document.getElementById("displayTotal").innerText = grandTotal.toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    document.getElementById("displayTax").innerText = grandTax.toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    document.getElementById("displayNet").innerText = netAmount.toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });
}
