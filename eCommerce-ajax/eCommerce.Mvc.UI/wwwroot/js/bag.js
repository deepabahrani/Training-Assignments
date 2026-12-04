// Bag page: reads product ids from this browser, asks the server for their current details/prices,
// and lets the shopper change quantities or remove items. Checkout is intentionally not built yet.
(() => {
    const root = document.getElementById("bag-root");
    if (!root || !window.SereinBag) return;

    const { read, write, MAX_QTY } = window.SereinBag;
    const itemsUrl = root.dataset.itemsUrl;
    const shopUrl = root.dataset.shopUrl;
    const inr = new Intl.NumberFormat("en-IN", { style: "currency", currency: "INR", maximumFractionDigits: 0 });

    // Tiny DOM helper: text is always set with textContent, so product names can never inject HTML.
    const el = (tag, props = {}, ...children) => {
        const node = document.createElement(tag);
        for (const [key, value] of Object.entries(props)) {
            if (key === "class") node.className = value;
            else if (key === "text") node.textContent = value;
            else if (key.startsWith("on")) node.addEventListener(key.slice(2), value);
            else if (value !== false && value !== null && value !== undefined) node.setAttribute(key, value === true ? "" : value);
        }
        children.flat().forEach(c => c && node.append(c));
        return node;
    };

    let products = new Map();

    const emptyState = () => el("div", { class: "empty" },
        el("p", {}, el("strong", { text: "Your bag is empty." })),
        el("p", { class: "muted", text: "Add something you like and it will wait for you here." }),
        el("a", { class: "btn btn-primary", href: shopUrl, text: "Shop all footwear" }));

    const setQuantity = (id, quantity) => {
        const items = read();
        const item = items.find(i => i.productId === id);
        if (!item) return;
        if (quantity <= 0) items.splice(items.indexOf(item), 1);
        else item.quantity = quantity;
        write(items);
        render();
    };

    const row = (item, p) => {
        const limit = Math.max(0, Math.min(MAX_QTY, p.stock));
        const qty = Math.min(item.quantity, limit || item.quantity);
        const soldOut = p.stock <= 0;

        return el("li", { class: "bag-item" },
            el("a", { class: "bag-thumb", href: p.url, tabindex: "-1", "aria-hidden": "true" },
                el("img", { src: p.image, alt: "", width: "104", height: "104" })),
            el("div", {},
                el("a", { class: "bag-name", href: p.url, text: p.name }),
                p.category && el("p", { class: "bag-meta", text: p.category }),
                soldOut
                    ? el("p", { class: "bag-note", text: "Sold out. Remove it to continue." })
                    : el("div", { class: "bag-controls" },
                        el("div", { class: "stepper", role: "group", "aria-label": "Quantity for " + p.name },
                            el("button", { type: "button", "aria-label": "Decrease quantity", disabled: qty <= 1, onclick: () => setQuantity(p.id, qty - 1), text: "−" }),
                            el("output", { "aria-live": "polite", text: String(qty) }),
                            el("button", { type: "button", "aria-label": "Increase quantity", disabled: qty >= limit, onclick: () => setQuantity(p.id, qty + 1), text: "+" })),
                        el("button", { type: "button", class: "link-button", onclick: () => setQuantity(p.id, 0), text: "Remove" })),
                soldOut && el("button", { type: "button", class: "link-button", onclick: () => setQuantity(p.id, 0), text: "Remove" })),
            el("div", { class: "bag-line" },
                el("strong", { text: inr.format(p.price * qty) }),
                p.discount > 0 && el("del", { class: "muted", text: inr.format(p.unitPrice * qty) })));
    };

    const summary = lines => {
        const payable = lines.reduce((s, l) => s + l.p.price * l.qty, 0);
        const mrp = lines.reduce((s, l) => s + l.p.unitPrice * l.qty, 0);
        const units = lines.reduce((s, l) => s + l.qty, 0);
        const saved = mrp - payable;

        return el("aside", { class: "summary", "aria-label": "Order summary" },
            el("h2", { text: "Summary" }),
            el("div", { class: "summary-row" }, el("span", { text: units + (units === 1 ? " item" : " items") }), el("span", { text: inr.format(mrp) })),
            saved > 0 && el("div", { class: "summary-row saving" }, el("span", { text: "Discount" }), el("span", { text: "−" + inr.format(saved) })),
            el("div", { class: "summary-row total" }, el("span", { text: "Total" }), el("span", { text: inr.format(payable) })),
            el("button", { class: "btn btn-primary btn-block", type: "button", disabled: true, text: "Checkout" }),
            el("p", { class: "bag-note", text: "Checkout isn't available in this demo store yet." }));
    };

    function render() {
        const stored = read();
        root.replaceChildren();

        const lines = stored
            .filter(i => products.has(i.productId))
            .map(i => {
                const p = products.get(i.productId);
                const limit = Math.max(0, Math.min(MAX_QTY, p.stock));
                return { item: i, p, qty: p.stock <= 0 ? i.quantity : Math.min(i.quantity, limit) };
            });

        if (lines.length === 0) { root.append(emptyState()); return; }

        const payable = lines.filter(l => l.p.stock > 0);
        root.append(el("div", { class: "bag-layout" },
            el("ul", { class: "bag-list" }, lines.map(l => row(l.item, l.p))),
            summary(payable)));
    }

    async function load() {
        const stored = read();
        if (stored.length === 0) { render(); return; }

        try {
            const ids = stored.map(i => i.productId).join(",");
            const response = await fetch(`${itemsUrl}?ids=${encodeURIComponent(ids)}`, { headers: { Accept: "application/json" } });
            if (!response.ok) throw new Error("HTTP " + response.status);
            products = new Map((await response.json()).map(p => [p.id, p]));

            // Forget products that no longer exist, so the bag count in the header stays honest.
            const known = stored.filter(i => products.has(i.productId));
            if (known.length !== stored.length) write(known);
            render();
        } catch {
            root.replaceChildren(el("div", { class: "empty" },
                el("p", {}, el("strong", { text: "We couldn't load your bag." })),
                el("p", { class: "muted", text: "Check your connection and try again." }),
                el("button", { class: "btn btn-primary", type: "button", onclick: load, text: "Try again" })));
        }
    }

    load();
})();
