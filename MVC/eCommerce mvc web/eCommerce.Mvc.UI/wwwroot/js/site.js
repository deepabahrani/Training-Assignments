(() => {
    const body = document.body;
    const addUrl = body.dataset.addUrl;
    const badge = document.getElementById("cart-count");
    const toast = document.getElementById("cart-toast");
    const token = () => document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? "";

    let toastTimer;
    const showToast = (message, isError = false) => {
        if (!toast) return;
        toast.textContent = message;
        toast.classList.toggle("error", isError);
        toast.classList.add("show");
        clearTimeout(toastTimer);
        toastTimer = setTimeout(() => toast.classList.remove("show"), 2200);
    };

    document.addEventListener("click", async event => {
        const button = event.target.closest("[data-add-to-cart]");
        if (!button || button.disabled) return;

        button.disabled = true;
        try {
            const response = await fetch(addUrl, {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded",
                    "Accept": "application/json",              // lets the global exception handler reply with JSON
                    "RequestVerificationToken": token()
                },
                body: new URLSearchParams({ productId: button.dataset.addToCart, quantity: "1" })
            });

            // Rate limiter replies with plain text, not JSON.
            if (response.status === 429) throw new Error("Too many requests. Please wait a moment.");

            const data = await response.json().catch(() => ({}));
            if (!response.ok) throw new Error(data.message || "Could not add to bag.");

            if (badge) badge.textContent = data.count;
            showToast(data.message);
        } catch (error) {
            showToast(error.message || "Something went wrong.", true);
        } finally {
            button.disabled = false;
        }
    });
})();