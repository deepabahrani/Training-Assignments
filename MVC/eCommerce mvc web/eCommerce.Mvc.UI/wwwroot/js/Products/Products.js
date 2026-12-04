// Shop page pagination.
//
// How it fits together: the server has already filtered and sorted the products (see
// ProductRepository.SearchAsync) and rendered them all into #product-grid. This script shows
// one page of those cards at a time. Without JavaScript every card is simply visible, so the
// page still works.
//
// The current page lives in the URL (?page=2), so it can be bookmarked, shared, and the
// browser's Back/Forward buttons work. Changing a filter submits the form, which drops "page"
// and therefore returns to page 1.
//
// Markup it expects (see Areas/Products/Views/Home/Index.cshtml):
//   <div id="product-grid" data-page-size="12"> <article class="product-card">…</article> … </div>
//   <nav id="pagination" aria-label="Pagination"></nav>
(() => {
    const grid = document.getElementById("product-grid");
    const nav = document.getElementById("pagination");
    if (!grid || !nav) return;

    const cards = Array.from(grid.querySelectorAll(":scope > .product-card"));
    const pageSize = Math.max(1, Number(grid.dataset.pageSize) || 12);
    const totalPages = Math.max(1, Math.ceil(cards.length / pageSize));
    if (totalPages === 1) return; // everything fits on one page: nothing to do

    const clamp = n => Math.min(Math.max(n, 1), totalPages);
    const pageFromUrl = () => clamp(parseInt(new URLSearchParams(location.search).get("page"), 10) || 1);
    console.log("products found:", products.length, "page:", currentPage, "pageSize:", pageSize);
    // Same URL (keeps q, categoryId, gender, sort) with only ?page= changed.
    const urlFor = page => {
        const params = new URLSearchParams(location.search);
        if (page === 1) params.delete("page");
        else params.set("page", String(page));
        const query = params.toString();
        return location.pathname + (query ? "?" + query : "");
    };

    // 1 … 4 5 6 … 12  (always first, last, and the current page with its neighbours)
    const pageItems = current => {
        const wanted = new Set([1, totalPages, current - 1, current, current + 1].filter(p => p >= 1 && p <= totalPages));
        const sorted = [...wanted].sort((a, b) => a - b);
        const items = [];
        sorted.forEach((page, i) => {
            if (i > 0 && page - sorted[i - 1] > 1) items.push("gap");
            items.push(page);
        });
        return items;
    };

    const link = (label, page, { current = false, disabled = false, ariaLabel } = {}) => {
        const a = document.createElement("a");
        a.className = "page-link";
        a.textContent = label;
        if (ariaLabel) a.setAttribute("aria-label", ariaLabel);
        if (current) a.setAttribute("aria-current", "page");
        if (disabled) a.setAttribute("aria-disabled", "true");
        else {
            a.href = urlFor(page);
            a.dataset.page = String(page);
        }
        return a;
    };

    let currentPage = pageFromUrl();

    function render({ scroll = false } = {}) {
        const first = (currentPage - 1) * pageSize;
        const last = Math.min(first + pageSize, cards.length);
        cards.forEach((card, i) => { card.hidden = i < first || i >= last; });

        const list = document.createElement("ul");
        list.className = "page-list";
        const add = node => { const li = document.createElement("li"); li.append(node); list.append(li); };

        add(link("Previous", currentPage - 1, { disabled: currentPage === 1 }));
        pageItems(currentPage).forEach(item => {
            if (item === "gap") {
                const gap = document.createElement("span");
                gap.className = "page-gap";
                gap.textContent = "…";
                add(gap);
            } else {
                add(link(String(item), item, { current: item === currentPage, ariaLabel: "Page " + item }));
            }
        });
        add(link("Next", currentPage + 1, { disabled: currentPage === totalPages }));

        const info = document.createElement("p");
        info.className = "pagination-info";
        info.setAttribute("role", "status");
        info.textContent = `Showing ${first + 1}–${last} of ${cards.length}`;

        nav.replaceChildren(list, info);

        if (scroll) (document.querySelector(".result-line") || grid).scrollIntoView({ behavior: "smooth", block: "start" });
    }

    function goTo(page, { push = true } = {}) {
        const target = clamp(page);
        if (target === currentPage) return;
        currentPage = target;
        if (push) history.pushState({ page: target }, "", urlFor(target));
        render({ scroll: true });
    }

    nav.addEventListener("click", event => {
        const anchor = event.target.closest("a[data-page]");
        if (!anchor || event.metaKey || event.ctrlKey || event.shiftKey || event.button !== 0) return;
        event.preventDefault(); // we handle it without a reload; ctrl/cmd-click still opens a new tab
        goTo(Number(anchor.dataset.page));
    });

    window.addEventListener("popstate", () => {
        currentPage = pageFromUrl();
        render();
    });

    // Fix up an out-of-range ?page=99 so the address bar matches what is shown.
    if (new URLSearchParams(location.search).has("page") && String(currentPage) !== new URLSearchParams(location.search).get("page"))
        history.replaceState({ page: currentPage }, "", urlFor(currentPage));

    render();
})();