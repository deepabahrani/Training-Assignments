// Opens the Razorpay popup and, after payment, sends the result to the server for verification.
(() => {
    const button = document.getElementById("rzp-pay");
    const form = document.getElementById("verify-form");
    const message = document.getElementById("pay-message");
    if (!button || !form) return;

    const showError = text => { if (message) message.textContent = text; };

    button.addEventListener("click", () => {
        if (typeof Razorpay === "undefined") {
            showError("Could not load Razorpay. Check your internet connection and reload.");
            return;
        }
        showError("");

        const options = {
            key: button.dataset.key,
            amount: button.dataset.amount,
            currency: "INR",
            name: "Serein",
            description: "Order " + button.dataset.receipt,
            order_id: button.dataset.orderId,
            prefill: {
                name: button.dataset.name,
                email: button.dataset.email,
                contact: button.dataset.contact
            },
            theme: { color: "#5f7566" },
            handler: response => {
                // Payment done in the popup - now let OUR server verify the signature.
                form.elements["razorpay_order_id"].value = response.razorpay_order_id;
                form.elements["razorpay_payment_id"].value = response.razorpay_payment_id;
                form.elements["razorpay_signature"].value = response.razorpay_signature;
                button.disabled = true;
                button.textContent = "Verifying payment...";
                form.submit();
            },
            modal: { ondismiss: () => { button.disabled = false; } }
        };

        const rzp = new Razorpay(options);
        rzp.on("payment.failed", r => {
            showError((r.error && r.error.description) || "Payment failed. Please try again.");
            button.disabled = false;
        });
        button.disabled = true;
        rzp.open();
    });
})();
