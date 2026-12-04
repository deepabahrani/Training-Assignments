// SORTING: the "Sort by" dropdown.  Needs shop-list.js loaded first.
// The sort itself happens in SQL (ProductRepository.ApplySort); this only tells the core what was picked.
(() => {
    const sort = document.querySelector("#product-filters select[name='sort']");
    if (!sort || !window.ShopList) return;

    sort.addEventListener("change", () => window.ShopList.update({ sort: sort.value }));
})();
