// Shared behaviour for every page: the bag (kept in this browser), mobile menu, filters, image fallback.
(() => {
    const KEY = "serein-cart";
    const MAX_QTY = 10;

    // ---- Bag storage: [{ productId, quantity }] in localStorage ------------------------------
    const read = () => {
        try {
            const data = JSON.parse(localStorage.getItem(KEY) || "[]");
            return Array.isArray(data)
                ? data.filter(i => Number.isInteger(i.productId) && Number.isInteger(i.quantity) && i.quantity > 0)
                : [];
        } catch { return []; }
    };
    const write = items => {
        try { localStorage.setItem(KEY, JSON.stringify(items)); } catch { /* private mode: bag just won't persist */ }
        renderCount();
    };
    const count = () => read().reduce((sum, i) => sum + i.quantity, 0);

    const renderCount = () => {
        const badge = document.getElementById("cart-count");
        if (!badge) return;
        const n = count();
        badge.textContent = n;
        badge.hidden = n === 0;
    };

    const add = productId => {
        const items = read();
        const existing = items.find(i => i.productId === productId);
        if (existing) existing.quantity = Math.min(existing.quantity + 1, MAX_QTY);
        else items.push({ productId, quantity: 1 });
        write(items);
    };

    // bag.js uses this on the bag page.
    window.SereinBag = { read, write, MAX_QTY };
    renderCount();
    window.addEventListener("storage", renderCount);

    // ---- Add to bag buttons ------------------------------------------------------------------
    let toastTimer;
    const showToast = message => {
        const toast = document.getElementById("cart-toast");
        if (!toast) return;
        toast.textContent = message;
        toast.classList.add("show");
        clearTimeout(toastTimer);
        toastTimer = setTimeout(() => toast.classList.remove("show"), 1800);
    };

    document.addEventListener("click", event => {
        const button = event.target.closest("[data-add-to-cart]");
        if (!button || button.disabled) return;
        const productId = Number(button.dataset.addToCart);
        if (!Number.isInteger(productId)) return;
        add(productId);
        showToast("Added to your bag");
    });

    // ---- Mobile menu --------------------------------------------------------------------------
    const toggle = document.querySelector(".nav-toggle");
    const nav = document.getElementById("site-nav");
    if (toggle && nav) {
        toggle.addEventListener("click", () => {
            const open = nav.classList.toggle("is-open");
            toggle.setAttribute("aria-expanded", String(open));
        });
        document.addEventListener("keydown", e => {
            if (e.key === "Escape" && nav.classList.contains("is-open")) {
                nav.classList.remove("is-open");
                toggle.setAttribute("aria-expanded", "false");
                toggle.focus();
            }
        });
    }

    // ---- Shop filters: changing a dropdown applies it (the Apply button still works without JS) --
    document.querySelectorAll("select[data-auto-submit]").forEach(select =>
        select.addEventListener("change", () => select.form && select.form.submit()));

    // ---- Broken image -> placeholder (error events don't bubble, so listen in the capture phase) --
    document.addEventListener("error", event => {
        const img = event.target;
        if (!(img instanceof HTMLImageElement) || img.dataset.fallbackApplied) return;
        img.dataset.fallbackApplied = "true";
        img.src = new URL("Images/noimage.png", document.baseURI).pathname;
    }, true);
})();
