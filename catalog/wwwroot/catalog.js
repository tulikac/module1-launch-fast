(async () => {
    const meta = document.getElementById("meta");
    const grid = document.getElementById("grid");

    try {
        const response = await fetch("api/catalog");
        if (!response.ok) throw new Error(`HTTP ${response.status}`);
        const { info, items } = await response.json();

        meta.textContent = `Version ${info.version} · container ${info.instance}`;

        for (const item of items) {
            const card = document.createElement("article");
            card.className = "card";

            const top = document.createElement("div");
            top.className = "top";
            const category = document.createElement("span");
            category.className = "tag";
            category.textContent = item.category;
            top.append(category);
            if (item.isNew) {
                const badge = document.createElement("span");
                badge.className = "tag new";
                badge.textContent = "New";
                top.append(badge);
            }

            const name = document.createElement("h2");
            name.textContent = item.name;
            const sku = document.createElement("p");
            sku.className = "sku";
            sku.textContent = item.sku;
            const summary = document.createElement("p");
            summary.textContent = item.summary;
            const indication = document.createElement("p");
            indication.className = "indication";
            indication.textContent = `Indication: ${item.indication}`;

            card.append(top, name, sku, summary, indication);
            grid.append(card);
        }
    } catch (error) {
        meta.textContent = "Catalogue unavailable";
        grid.textContent = `Could not load the catalogue (${error.message}).`;
    }
})();
