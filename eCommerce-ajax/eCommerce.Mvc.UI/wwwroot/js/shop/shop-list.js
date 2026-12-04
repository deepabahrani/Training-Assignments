// CORE of the AJAX shop page. Load this first.
//
// It owns the one "state" object (q, categoryId, gender, sort, page), and does the work every
// feature shares: fetch the results from /Products/Home/List, swap them into #product-results,
// keep the address bar in sync (so links, refresh and Back/Forward work), and ignore stale replies.
//
// The other files only decide WHEN to change the state:
//   shop-filter.js      search box, category, gender
//   shop-sort.js        sort dropdown
//   shop-pagination.js  page links
// Each calls  ShopList.update({ ...changes })  and this file does the rest.
(() => {
    const results = document.getElementById("product-results");
    const form = document.getElementById("product-filters");
    if (!results || !form) return;

    const listUrl = results.dataset.listUrl;   // fragment endpoint
    const pageUrl = results.dataset.pageUrl;   // normal page URL shown in the address bar
    const live = document.getElementById("results-live");
    const heading = document.getElementById("shop-heading");
    const lead = document.getElementById("shop-lead");

    const KEYS = ["q", "categoryId", "gender", "sort", "page"];
    const DEFAULTS = { sort: "Featured", page: "1" };   // left out of the URL to keep it short

    const readUrl = () => {
        const params = new URLSearchParams(location.search);
        return Object.fromEntries(KEYS.map(k => [k, params.get(k) ?? ""]));
    };

    const toQuery = s => {
        const params = new URLSearchParams();
        for (const k of KEYS) {
            const value = String(s[k] ?? "").trim();
            if (value && value !== DEFAULTS[k]) params.set(k, value);
        }
        return params.toString();
    };

    let state = readUrl();
    let controller = null;       // lets a newer request cancel an older one

    // Put the state back into the form controls (needed after Back/Forward and "Clear filters").
    const syncForm = () => {
        for (const name of ["q", "categoryId", "gender", "sort"]) {
            const field = form.elements[name];
            if (field) field.value = state[name] || (name === "sort" ? "Featured" : "");
        }
    };

    const showError = () => {
        results.innerHTML = "";
        const box = document.createElement("div");
        box.className = "empty";
        const title = document.createElement("p");
        title.innerHTML = "<strong>We couldn't load the products.</strong>";
        const hint = document.createElement("p");
        hint.className = "muted";
        hint.textContent = "Check your connection and try again.";
        const retry = document.createElement("button");
        retry.type = "button";
        retry.className = "btn btn-primary";
        retry.textContent = "Try again";
        retry.addEventListener("click", () => load());
        box.append(title, hint, retry);
        results.append(box);
    };

    async function load({ push = true, scroll = false } = {}) {
        controller?.abort();
        const mine = controller = new AbortController();

        results.classList.add("is-loading");
        results.setAttribute("aria-busy", "true");

        try {
            const qs = toQuery(state);
            const response = await fetch(listUrl + (qs ? "?" + qs : ""), {
                headers: { "X-Requested-With": "XMLHttpRequest" },
                signal: mine.signal
            });
            if (!response.ok) throw new Error("HTTP " + response.status);

            results.innerHTML = await response.text();

            // The server clamps a page that is too high (?page=99), so trust the page it really rendered.
            const meta = results.querySelector("#results-meta");
            if (meta) {
                state.page = meta.dataset.page || "1";
                if (heading) heading.textContent = meta.dataset.heading;
                if (lead) lead.textContent = meta.dataset.lead;
                document.title = document.title.replace(/^.*?( - Serein)$/, (meta.dataset.heading === "All footwear" ? "Shop" : meta.dataset.heading) + "$1");
                if (live) live.textContent = meta.dataset.summary;
            }

            const finalQuery = toQuery(state);
            if (push) history.pushState(null, "", pageUrl + (finalQuery ? "?" + finalQuery : ""));

            if (scroll) {
                results.scrollIntoView({ behavior: "smooth", block: "start" });
                results.tabIndex = -1;                       // keyboard users land at the top of the new page
                results.focus({ preventScroll: true });
            }
        } catch (error) {
            if (error.name === "AbortError") return;         // replaced by a newer request: not an error
            showError();
        } finally {
            if (controller === mine) {
                results.classList.remove("is-loading");
                results.removeAttribute("aria-busy");
            }
        }
    }

    // Back / Forward: re-read the URL, refresh the form, reload the results without adding history.
    window.addEventListener("popstate", () => {
        state = readUrl();
        syncForm();
        load({ push: false });
    });

    window.ShopList = {
        /** Change part of the state and reload. Anything but a page change goes back to page 1. */
        update(changes = {}, { scroll = false } = {}) {
            const pageChanged = Object.prototype.hasOwnProperty.call(changes, "page");
            Object.assign(state, changes);
            if (!pageChanged) state.page = "1";
            return load({ scroll });
        },
        syncForm,
        get state() { return { ...state }; }
    };
})();
