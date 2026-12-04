// FILTERING: search box, category and gender.  Needs shop-list.js loaded first.
(() => {
    const form = document.getElementById("product-filters");
    const results = document.getElementById("product-results");
    if (!form || !results || !window.ShopList) return;

    const search = form.elements["q"];
    const category = form.elements["categoryId"];
    const gender = form.elements["gender"];

    // Results update on their own now, so the Apply button (needed without JavaScript) is hidden.
    form.querySelector("[data-apply]")?.setAttribute("hidden", "");

    // Search while typing, but wait until the person pauses so we don't send a request per keystroke.
    let timer;
    search.addEventListener("input", () => {
        clearTimeout(timer);
        timer = setTimeout(() => window.ShopList.update({ q: search.value.trim() }), 300);
    });

    [category, gender].forEach(select =>
        select.addEventListener("change", () => window.ShopList.update({ [select.name]: select.value })));

    // Pressing Enter in the search box: apply immediately, no page reload.
    form.addEventListener("submit", event => {
        event.preventDefault();
        clearTimeout(timer);
        window.ShopList.update({ q: search.value.trim(), categoryId: category.value, gender: gender.value });
    });

    // "Clear filters" links live inside the results (which get replaced), so listen on the container.
    results.addEventListener("click", event => {
        const clear = event.target.closest("[data-clear-filters]");
        if (!clear || event.metaKey || event.ctrlKey || event.shiftKey || event.button !== 0) return;
        event.preventDefault();
        clearTimeout(timer);
        window.ShopList.update({ q: "", categoryId: "", gender: "", sort: "Featured" });
        window.ShopList.syncForm();
    });
})();
