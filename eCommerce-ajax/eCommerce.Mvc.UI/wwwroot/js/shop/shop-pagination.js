// PAGINATION: Previous / Next / page-number links.  Needs shop-list.js loaded first.
// The pager is drawn by the server (_ProductList.cshtml) with real links, so they also work without
// JavaScript. Here we just intercept the click and load that page with AJAX instead of reloading.
(() => {
    const results = document.getElementById("product-results");
    if (!results || !window.ShopList) return;

    // The pager is replaced with every response, so listen on the container that stays.
    results.addEventListener("click", event => {
        const link = event.target.closest("a[data-page]");
        if (!link) return;
        if (event.metaKey || event.ctrlKey || event.shiftKey || event.button !== 0) return; // allow "open in new tab"

        event.preventDefault();
        window.ShopList.update({ page: link.dataset.page }, { scroll: true });
    });
})();
