(function () {
    const workstationSelect = document.getElementById("workstationSelect");
    const currentWorkstation = document.getElementById("currentWorkstation");
    const packageGrid = document.getElementById("packageGrid");
    const icnInput = document.getElementById("icnInput");
    const scanLabelButton = document.getElementById("scanLabelButton");
    const createPackageButton = document.getElementById("createPackageButton");
    const scanLayerButton = document.getElementById("scanLayerButton");
    const messageDialog = document.getElementById("messageDialog");
    const dialogMessage = document.getElementById("dialogMessage");

    function showMessage(message) {
        dialogMessage.textContent = message;

        if (typeof messageDialog.showModal === "function") {
            messageDialog.showModal();
            return;
        }

        window.alert(message);
    }

    function renderPackages(packages) {
        packageGrid.innerHTML = "";

        if (!packages.length) {
            const emptyState = document.createElement("p");
            emptyState.className = "empty-state";
            emptyState.textContent = packageGrid.dataset.emptyMessage;
            packageGrid.appendChild(emptyState);
            return;
        }

        packages.forEach((packageItem) => {
            const card = document.createElement("article");
            card.className = "package-card";
            card.dataset.status = packageItem.status.toLowerCase();

            card.innerHTML = `
                <div class="package-meta">
                    <span class="field-label">Package ICN</span>
                    <strong>${escapeHtml(packageItem.packageIcn)}</strong>
                    <span class="field-label">Production Run ID</span>
                    <strong>${escapeHtml(packageItem.productionRunId)}</strong>
                    <span class="field-label">Current Layer</span>
                    <strong>${packageItem.currentLayer} / ${packageItem.totalLayers}</strong>
                </div>
                <div class="package-visual">
                    <div class="queue-code">${escapeHtml(packageItem.queueCode)}</div>
                    <div class="layer-row">
                        <div class="layer-code">${escapeHtml(packageItem.layerCode)}</div>
                        <div class="quantity">${packageItem.quantity}</div>
                    </div>
                </div>
                <div class="package-status">${escapeHtml(packageItem.status)}</div>
            `;

            packageGrid.appendChild(card);
        });
    }

    function escapeHtml(value) {
        return String(value)
            .replaceAll("&", "&amp;")
            .replaceAll("<", "&lt;")
            .replaceAll(">", "&gt;")
            .replaceAll('"', "&quot;")
            .replaceAll("'", "&#039;");
    }

    async function loadPackages(workstation) {
        currentWorkstation.textContent = workstation;
        packageGrid.setAttribute("aria-busy", "true");

        try {
            const response = await fetch(`/api/packages?workstation=${encodeURIComponent(workstation)}`);

            if (!response.ok) {
                throw new Error("Could not load packages.");
            }

            const packages = await response.json();
            renderPackages(packages);
        } catch (error) {
            showMessage(error.message);
        } finally {
            packageGrid.removeAttribute("aria-busy");
        }
    }

    workstationSelect.addEventListener("change", (event) => {
        loadPackages(event.target.value);
    });

    icnInput.addEventListener("keydown", (event) => {
        if (event.key !== "Enter") {
            return;
        }

        event.preventDefault();
        const scannedValue = icnInput.value.trim();

        if (scannedValue.length > 0) {
            showMessage(scannedValue);
        }
    });

    scanLabelButton.addEventListener("click", () => {
        icnInput.focus();
    });

    createPackageButton.addEventListener("click", () => {
        showMessage("New Package Creating");
    });

    scanLayerButton.addEventListener("click", () => {
        showMessage("Scanning Package Layer");
    });
})();

