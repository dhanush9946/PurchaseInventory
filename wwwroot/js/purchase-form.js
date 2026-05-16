let rowIndex = 1;

// =========================
// ADD NEW ROW
// =========================

document.getElementById("addRowBtn")
    .addEventListener("click", addRow);

function addRow() {

    const tbody =
        document.getElementById("purchaseBody");

    const row = document.createElement("tr");

    row.innerHTML = `

        <td>
            <select name="Lines[${rowIndex}].ProductId"
                    class="form-select product-select">

                <option value="">
                    Select Product
                </option>

                ${getProductOptions()}
            </select>
        </td>

        <td>
            <input name="Lines[${rowIndex}].LotNumber"
                   class="form-control" />
        </td>

        <td>
            <input type="date"
                   name="Lines[${rowIndex}].ExpiryDate"
                   class="form-control" />
        </td>

        <td>
            <input type="number"
                   step="0.001"
                   name="Lines[${rowIndex}].Quantity"
                   class="form-control qty"
                   value="0" />
        </td>

        <td>
            <input type="number"
                   step="0.01"
                   name="Lines[${rowIndex}].Rate"
                   class="form-control rate"
                   value="0" />
        </td>

        <td>
            <input type="number"
                   step="0.01"
                   name="Lines[${rowIndex}].DiscountAmount"
                   class="form-control discount"
                   value="0" />
        </td>

        <td>
            <input type="text"
                   class="form-control tax-display"
                   readonly />
        </td>

        <td>
            <input type="text"
                   class="form-control line-total"
                   readonly />
        </td>

        <td>
            <input type="text"
                   class="form-control net-amount"
                   readonly />
        </td>

        <td>
            <button type="button"
                    class="btn btn-danger remove-row">
                X
            </button>
        </td>
    `;

    tbody.appendChild(row);

    rowIndex++;
}

// =========================
// REMOVE ROW
// =========================

document.addEventListener("click", function (e) {

    if (e.target.classList.contains("remove-row")) {

        e.target.closest("tr").remove();

        recalcTotals();
    }
});

// =========================
// AUTO CALCULATE
// =========================

document.addEventListener("input", function (e) {

    if (
        e.target.classList.contains("qty") ||
        e.target.classList.contains("rate") ||
        e.target.classList.contains("discount")
    ) {
        recalcRow(e.target.closest("tr"));
    }
});

// =========================
// PRODUCT CHANGE
// =========================

document.addEventListener("change", function (e) {

    if (e.target.classList.contains("product-select")) {

        recalcRow(e.target.closest("tr"));
    }
});

// =========================
// RECALCULATE SINGLE ROW
// =========================

function recalcRow(row) {

    const productSelect =
        row.querySelector(".product-select");

    const qty =
        parseFloat(
            row.querySelector(".qty").value
        ) || 0;

    const rate =
        parseFloat(
            row.querySelector(".rate").value
        ) || 0;

    const discount =
        parseFloat(
            row.querySelector(".discount").value
        ) || 0;

    const selectedOption =
        productSelect.options[
        productSelect.selectedIndex
        ];

    const taxPercentage =
        parseFloat(
            selectedOption.dataset.tax
        ) || 0;

    // =========================
    // CALCULATIONS
    // =========================

    const lineTotal =
        (qty * rate) - discount;

    const taxAmount =
        (lineTotal * taxPercentage) / 100;

    const netAmount =
        lineTotal + taxAmount;

    // =========================
    // UPDATE UI
    // =========================

    row.querySelector(".tax-display").value =
        taxPercentage.toFixed(2);

    row.querySelector(".line-total").value =
        lineTotal.toFixed(2);

    row.querySelector(".net-amount").value =
        netAmount.toFixed(2);

    // =========================
    // UPDATE FOOTER TOTALS
    // =========================

    recalcTotals();
}

// =========================
// RECALCULATE FOOTER TOTALS
// =========================

function recalcTotals() {

    let totalAmount = 0;
    let totalTax = 0;
    let netAmount = 0;

    document.querySelectorAll("#purchaseBody tr")
        .forEach(row => {

            const lineTotal =
                parseFloat(
                    row.querySelector(".line-total").value
                ) || 0;

            const lineNet =
                parseFloat(
                    row.querySelector(".net-amount").value
                ) || 0;

            const tax =
                lineNet - lineTotal;

            totalAmount += lineTotal;
            totalTax += tax;
            netAmount += lineNet;
        });

    document.getElementById("totalAmount").value =
        totalAmount.toFixed(2);

    document.getElementById("totalTax").value =
        totalTax.toFixed(2);

    document.getElementById("netAmount").value =
        netAmount.toFixed(2);
}

// =========================
// PRODUCT OPTIONS HELPER
// =========================

function getProductOptions() {

    const firstSelect =
        document.querySelector(".product-select");

    return firstSelect.innerHTML;
}